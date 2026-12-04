using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier
{
    public class ImageClassifierService
    {
        private readonly MLContext _mlContext;
        private readonly string _modelPath;
        private ITransformer? _model;
        private PredictionEngine<ImageModelInput, ImageModelOutput>? _predictionEngine;
        private string[] _classLabels = Array.Empty<string>();

        public bool IsModelLoaded => _predictionEngine != null;

        public ImageClassifierService(string modelPath)
        {
            _modelPath = modelPath;
            _mlContext = new MLContext();
        }

        public void LoadModel()
        {
            if (string.IsNullOrWhiteSpace(_modelPath) || !File.Exists(_modelPath))
                throw new FileNotFoundException($"Model dosyası bulunamadı:\n{_modelPath}\nÖnce 'Modeli Eğit' butonuna basın.");

            try
            {
                _model = _mlContext.Model.Load(_modelPath, out DataViewSchema inputSchema);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageModelInput, ImageModelOutput>(_model);
                _classLabels = ExtractClassLabels(inputSchema);
            }
            catch (Exception ex)
            {
                _model = null;
                _predictionEngine = null;
                throw new InvalidOperationException($"Model dosyası yüklenirken hata oluştu:\n{ex.Message}", ex);
            }
        }

        private string[] ExtractClassLabels(DataViewSchema schema)
        {
            var labelColumn = schema.GetColumnOrNull("LabelAsKey");
            if (labelColumn.HasValue)
            {
                VBuffer<ReadOnlyMemory<char>> slotNames = default;
                labelColumn.Value.GetSlotNames(ref slotNames);
                var names = new List<string>();
                foreach (var item in slotNames.DenseValues())
                {
                    names.Add(item.ToString());
                }
                if (names.Count > 0)
                    return names.ToArray();
            }

            return Array.Empty<string>();
        }

        public ImagePredictionResult Predict(string imagePath)
        {
            if (_predictionEngine == null)
                LoadModel();

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                throw new FileNotFoundException($"Seçilen görüntü dosyası bulunamadı:\n{imagePath}");

            string ext = Path.GetExtension(imagePath).ToLowerInvariant();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".bmp" };
            if (!allowed.Contains(ext))
                throw new InvalidOperationException("Desteklenmeyen dosya formatı. Lütfen .jpg, .jpeg, .png veya .bmp seçin.");

            byte[] imageBytes;
            try
            {
                imageBytes = File.ReadAllBytes(imagePath);
                if (imageBytes.Length == 0)
                    throw new InvalidOperationException("Seçilen görüntü dosyası boş.");
            }
            catch (Exception ex) when (ex is not InvalidOperationException)
            {
                throw new IOException($"Görüntü dosyası okunamadı:\n{ex.Message}", ex);
            }

            var input = new ImageModelInput
            {
                Image = imageBytes,
                ImagePath = imagePath
            };

            ImageModelOutput output = _predictionEngine!.Predict(input);

            var result = new ImagePredictionResult
            {
                PredictedLabel = string.IsNullOrWhiteSpace(output.PredictedLabel) ? "Bilinmeyen" : output.PredictedLabel
            };

            if (output.Score != null && output.Score.Length > 0)
            {
                for (int i = 0; i < output.Score.Length; i++)
                {
                    string labelName = (i < _classLabels.Length) ? _classLabels[i] : $"Sınıf {i + 1}";
                    result.AllScores[labelName] = output.Score[i];
                }

                float maxScore = output.Score.Max();
                result.Confidence = maxScore;

                if (string.IsNullOrWhiteSpace(output.PredictedLabel) && _classLabels.Length == output.Score.Length)
                {
                    int maxIndex = Array.IndexOf(output.Score, maxScore);
                    if (maxIndex >= 0)
                        result.PredictedLabel = _classLabels[maxIndex];
                }
            }

            return result;
        }
    }
}