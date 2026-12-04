using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private PictureBox _pbPreview = null!;
        private Button _btnSelectImage = null!;
        private Button _btnTrainModel = null!;
        private Label _lblPredictedLabel = null!;
        private Label _lblConfidence = null!;
        private Label _lblStatus = null!;
        private ListBox _lstAllScores = null!;

        private readonly string _datasetPath;
        private readonly string _modelPath;
        private readonly ModelTrainerService _trainerService;
        private readonly ImageClassifierService _classifierService;

        public Form1()
        {
            InitializeComponent();

            _datasetPath = FindDatasetFolder();
            _modelPath = Path.Combine(AppContext.BaseDirectory, "models", "MLModel.zip");

            _trainerService = new ModelTrainerService();
            _classifierService = new ImageClassifierService(_modelPath);

            BuildFormUi();
            TryLoadExistingModelOnStartup();
        }

        private static string FindDatasetFolder()
        {
            string baseDir = AppContext.BaseDirectory;
            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "dataset")),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "dataset")),
                Path.Combine(baseDir, "dataset")
            };

            foreach (string path in candidates)
            {
                if (Directory.Exists(path))
                    return path;
            }

            return candidates[0];
        }

        private void BuildFormUi()
        {
            Text = "YMH219 - ML.NET Görüntü Sınıflandırma";
            ClientSize = new Size(860, 520);
            StartPosition = FormStartPosition.CenterScreen;

            _pbPreview = new PictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(460, 420),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            _btnSelectImage = new Button
            {
                Text = "Görüntü Seç ve Tahmin Et",
                Location = new Point(16, 452),
                Size = new Size(220, 42),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            _btnSelectImage.Click += BtnSelectImage_Click;

            _btnTrainModel = new Button
            {
                Text = "Modeli Eğit (dataset)",
                Location = new Point(256, 452),
                Size = new Size(220, 42),
                Font = new Font("Segoe UI", 10f)
            };
            _btnTrainModel.Click += async (_, _) => await TrainModelAsync();

            var grpResult = new GroupBox
            {
                Text = "Tahmin Sonucu",
                Location = new Point(496, 16),
                Size = new Size(346, 420),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            _lblPredictedLabel = new Label
            {
                Text = "Kategori: -",
                Location = new Point(16, 36),
                Size = new Size(314, 34),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            _lblConfidence = new Label
            {
                Text = "Güven Skoru: -",
                Location = new Point(16, 76),
                Size = new Size(314, 30),
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.DarkGreen
            };

            var lblScoresTitle = new Label
            {
                Text = "Tüm Sınıfların Olasılıkları:",
                Location = new Point(16, 118),
                Size = new Size(314, 24),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _lstAllScores = new ListBox
            {
                Location = new Point(16, 146),
                Size = new Size(314, 254),
                Font = new Font("Consolas", 9.5f)
            };

            grpResult.Controls.AddRange(new Control[]
            {
                _lblPredictedLabel,
                _lblConfidence,
                lblScoresTitle,
                _lstAllScores
            });

            _lblStatus = new Label
            {
                Text = "Durum: Hazır",
                Location = new Point(496, 458),
                Size = new Size(346, 32),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.DimGray
            };

            Controls.AddRange(new Control[]
            {
                _pbPreview,
                _btnSelectImage,
                _btnTrainModel,
                grpResult,
                _lblStatus
            });
        }

        private void TryLoadExistingModelOnStartup()
        {
            if (File.Exists(_modelPath))
            {
                try
                {
                    _classifierService.LoadModel();
                    _lblStatus.Text = "Durum: Eğitilmiş model yüklendi.";
                    _lblStatus.ForeColor = Color.ForestGreen;
                }
                catch (Exception ex)
                {
                    _lblStatus.Text = $"Model yüklenemedi: {ex.Message}";
                    _lblStatus.ForeColor = Color.Firebrick;
                }
            }
            else
            {
                _lblStatus.Text = "Durum: Model henüz eğitilmedi. 'Modeli Eğit' butonuna basın.";
                _lblStatus.ForeColor = Color.DarkOrange;
            }
        }

        private async Task TrainModelAsync()
        {
            _btnTrainModel.Enabled = false;
            _btnSelectImage.Enabled = false;
            _lblStatus.Text = "Durum: Model eğitiliyor, lütfen bekleyin...";
            _lblStatus.ForeColor = Color.Navy;

            try
            {
                await Task.Run(() => _trainerService.TrainAndSaveModel(_datasetPath, _modelPath));
                _classifierService.LoadModel();

                _lblStatus.Text = "Durum: Eğitim tamamlandı ve model kaydedildi.";
                _lblStatus.ForeColor = Color.ForestGreen;
                MessageBox.Show("Model başarıyla eğitildi ve kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _lblStatus.Text = $"Eğitim hatası: {ex.Message}";
                _lblStatus.ForeColor = Color.Firebrick;
                MessageBox.Show($"Model eğitilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnTrainModel.Enabled = true;
                _btnSelectImage.Enabled = true;
            }
        }

        private void BtnSelectImage_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak Görüntüyü Seçin",
                Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            string selectedFile = dialog.FileName;

            try
            {
                Image? oldImage = _pbPreview.Image;
                using (var fs = new FileStream(selectedFile, FileMode.Open, FileAccess.Read))
                using (var tempImg = Image.FromStream(fs))
                {
                    _pbPreview.Image = new Bitmap(tempImg);
                }
                oldImage?.Dispose();

                ImagePredictionResult result = _classifierService.Predict(selectedFile);

                _lblPredictedLabel.Text = $"Kategori: {result.PredictedLabel}";
                _lblConfidence.Text = $"Güven Skoru: {result.ConfidencePercentText}";

                _lstAllScores.Items.Clear();
                foreach (var pair in result.AllScores.OrderByDescending(x => x.Value))
                {
                    _lstAllScores.Items.Add($"{pair.Key,-15} : %{pair.Value * 100:0.0}");
                }

                _lblStatus.Text = $"Durum: '{Path.GetFileName(selectedFile)}' tahmin edildi.";
                _lblStatus.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                _lblPredictedLabel.Text = "Kategori: Hata";
                _lblConfidence.Text = "Güven Skoru: -";
                _lstAllScores.Items.Clear();
                _lblStatus.Text = $"Hata: {ex.Message}";
                _lblStatus.ForeColor = Color.Firebrick;

                MessageBox.Show(ex.Message, "İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}