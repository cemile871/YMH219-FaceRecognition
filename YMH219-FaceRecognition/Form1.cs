using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture? camera;
        private CascadeClassifier? detector;

        private PictureBox picture = new PictureBox();
        private Label status = new Label();
        private TextBox txtLabel = new TextBox();
        private ListBox samples = new ListBox();

        private System.Windows.Forms.Timer timer =
            new System.Windows.Forms.Timer();

        private int faceCount = 0;

        public Form1()
        {
            InitializeComponent();
            Controls.Clear();
            CreateInterface();

            timer.Interval = 100;
            timer.Tick += CameraTick;
        }

        private void CreateInterface()
        {
            Text = "YMH219 - OpenCV Yüz Algılama";
            ClientSize = new System.Drawing.Size(940, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 247);

            Label title = new Label()
            {
                Text = "YÜZ ALGILAMA VE ETİKETLEME",
                Location = new System.Drawing.Point(20, 10),
                Size = new System.Drawing.Size(900, 45),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(title);

            picture.Location =
                new System.Drawing.Point(20, 70);

            picture.Size =
                new System.Drawing.Size(650, 460);

            picture.BackColor = Color.Black;
            picture.SizeMode = PictureBoxSizeMode.Zoom;

            Controls.Add(picture);

            AddButton("Model Seç", 20, 550,
                Color.SlateGray, LoadModel);

            AddButton("Kamera Başlat", 185, 550,
                Color.SeaGreen, StartCamera);

            AddButton("Kamera Durdur", 350, 550,
                Color.Firebrick, StopCamera);

            AddButton("Görüntü Seç", 515, 550,
                Color.RoyalBlue, SelectImage);

            Label lbl = new Label()
            {
                Text = "Yerel Örnek Etiketleri",
                Location = new System.Drawing.Point(690, 75),
                Size = new System.Drawing.Size(230, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            Controls.Add(lbl);

            txtLabel.Location =
                new System.Drawing.Point(690, 115);

            txtLabel.Size =
                new System.Drawing.Size(220, 30);

            txtLabel.PlaceholderText = "Örnek etiketi girin";

            Controls.Add(txtLabel);

            AddButton("Etiket Ekle", 690, 155,
                Color.SeaGreen, AddSample);

            samples.Location =
                new System.Drawing.Point(690, 210);

            samples.Size =
                new System.Drawing.Size(220, 320);

            Controls.Add(samples);

            status.Location =
                new System.Drawing.Point(20, 610);

            status.Size =
                new System.Drawing.Size(900, 30);

            status.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            status.ForeColor = Color.DarkBlue;
            status.Text = "Durum: Önce XML modeli seçin.";

            Controls.Add(status);
        }

        private void AddButton(
            string text, int x, int y,
            Color color, Action action)
        {
            Button button = new Button()
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(155, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.Click += (s, e) => action();

            Controls.Add(button);
        }

        private void LoadModel()
        {
            StopCamera();

            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "XML Modeli (*.xml)|*.xml";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var newDetector =
                    new CascadeClassifier(dialog.FileName);

                if (newDetector.Empty())
                {
                    newDetector.Dispose();

                    throw new Exception(
                        "Model dosyası geçersiz.");
                }

                detector?.Dispose();
                detector = newDetector;

                status.Text =
                    "Durum: Yüz algılama modeli hazır.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Model hatası: " + ex.Message);
            }
        }

        private bool CheckModel()
        {
            if (detector == null)
            {
                MessageBox.Show(
                    "Önce XML model dosyasını seçin.");

                return false;
            }

            return true;
        }

        private void StartCamera()
        {
            if (!CheckModel())
                return;

            StopCamera();

            try
            {
                camera = new VideoCapture(0);

                if (!camera.IsOpened())
                    throw new Exception("Kamera açılamadı.");

                timer.Start();

                status.Text = "Durum: Kamera çalışıyor.";
            }
            catch (Exception ex)
            {
                StopCamera();

                MessageBox.Show(
                    "Kamera hatası: " + ex.Message);
            }
        }

        private void CameraTick(object? sender, EventArgs e)
        {
            try
            {
                if (camera == null)
                    return;

                using Mat frame = new Mat();

                if (camera.Read(frame) && !frame.Empty())
                    DetectFaces(frame);
                else
                    throw new Exception(
                        "Kameradan görüntü alınamadı.");
            }
            catch (Exception ex)
            {
                StopCamera();

                MessageBox.Show(
                    "Görüntü hatası: " + ex.Message);
            }
        }

        private void StopCamera()
        {
            timer.Stop();

            camera?.Release();
            camera?.Dispose();
            camera = null;

            status.Text = "Durum: Kamera durduruldu.";
        }

        private void SelectImage()
        {
            if (!CheckModel())
                return;

            StopCamera();

            using OpenFileDialog dialog =
                new OpenFileDialog();

            dialog.Filter =
                "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using Mat image =
                    Cv2.ImRead(dialog.FileName);

                if (image.Empty())
                    throw new Exception(
                        "Görüntü açılamadı.");

                DetectFaces(image);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dosya hatası: " + ex.Message);
            }
        }

        private void DetectFaces(Mat frame)
        {
            if (detector == null)
                return;

            using Mat gray = new Mat();

            Cv2.CvtColor(
                frame, gray,
                ColorConversionCodes.BGR2GRAY);

            Cv2.EqualizeHist(gray, gray);

            Rect[] faces = detector.DetectMultiScale(
                gray, 1.1, 5,
                HaarDetectionTypes.ScaleImage,
                new OpenCvSharp.Size(40, 40));

            faceCount = faces.Length;

            foreach (Rect face in faces)
            {
                Cv2.Rectangle(
                    frame, face,
                    new Scalar(0, 255, 0), 3);

                Cv2.PutText(
                    frame,
                    "Yuz algilandi",
                    new OpenCvSharp.Point(
                        face.X, Math.Max(20, face.Y - 10)),
                    HersheyFonts.HersheySimplex,
                    0.7,
                    new Scalar(0, 255, 0),
                    2);
            }

            Bitmap bitmap = BitmapConverter.ToBitmap(frame);

            var oldImage = picture.Image;

            picture.Image = bitmap;

            oldImage?.Dispose();

            status.Text =
                "Durum: Algılanan yüz sayısı: " + faceCount;
        }

        private void AddSample()
        {
            if (faceCount == 0)
            {
                MessageBox.Show(
                    "Önce yüz içeren bir görüntü açın.");

                return;
            }

            if (string.IsNullOrWhiteSpace(txtLabel.Text))
            {
                MessageBox.Show("Bir örnek etiketi girin.");

                return;
            }

            samples.Items.Add(
                txtLabel.Text.Trim() +
                " | Yüz sayısı: " + faceCount);

            status.Text =
                "Durum: Örnek elle etiketlendi: " +
                txtLabel.Text.Trim();

            txtLabel.Clear();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            StopCamera();

            timer.Dispose();
            detector?.Dispose();
            picture.Image?.Dispose();

            base.OnFormClosing(e);
        }
    }
}