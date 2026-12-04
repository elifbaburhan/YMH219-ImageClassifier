using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ImageClassifier
{
    public class ImageDataItem
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class RawImageRecord
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public string Label { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }

    public class ImageModelInput
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public uint LabelAsKey { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class ImageModelOutput
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    public class ModelTrainerService
    {
        private readonly MLContext _mlContext;

        public ModelTrainerService()
        {
            _mlContext = new MLContext(seed: 1);
        }

        public List<ImageDataItem> LoadDatasetItems(string datasetFolderPath)
        {
            if (string.IsNullOrWhiteSpace(datasetFolderPath) || !Directory.Exists(datasetFolderPath))
                throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı:\n{datasetFolderPath}");

            string[] categoryDirs = Directory.GetDirectories(datasetFolderPath);
            if (categoryDirs.Length < 2)
                throw new InvalidOperationException("En az 2 kategori alt klasörü gereklidir (örneğin dataset/Kedi ve dataset/Kopek).");

            string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp" };
            var items = new List<ImageDataItem>();
            int validCategoryCount = 0;

            foreach (string categoryDir in categoryDirs)
            {
                string labelName = Path.GetFileName(categoryDir);
                var files = Directory.GetFiles(categoryDir)
                    .Where(f => extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                    .ToList();

                int validInCategory = 0;

                foreach (string file in files)
                {
                    if (IsValidImageFile(file))
                    {
                        items.Add(new ImageDataItem
                        {
                            ImagePath = file,
                            Label = labelName
                        });
                        validInCategory++;
                    }
                }

                if (validInCategory >= 2)
                    validCategoryCount++;
            }

            if (validCategoryCount < 2 || items.Count < 4)
                throw new InvalidOperationException("Eğitim için en az 2 kategoride ve her birinde en az 2 geçerli görsel bulunmalıdır.");

            return items;
        }

        private static bool IsValidImageFile(string filePath)
        {
            try
            {
                var info = new FileInfo(filePath);
                if (!info.Exists || info.Length == 0)
                    return false;

                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                using Image img = Image.FromStream(fs);
                return img.Width > 8 && img.Height > 8;
            }
            catch
            {
                return false;
            }
        }

        public void TrainAndSaveModel(string datasetFolderPath, string modelOutputPath)
        {
            List<ImageDataItem> items = LoadDatasetItems(datasetFolderPath);

            var records = new List<RawImageRecord>(items.Count);
            foreach (ImageDataItem item in items)
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(item.ImagePath);
                    if (bytes.Length > 0)
                    {
                        records.Add(new RawImageRecord
                        {
                            Image = bytes,
                            Label = item.Label,
                            ImagePath = item.ImagePath
                        });
                    }
                }
                catch
                {
                    // Okunamayan dosya atlanır.
                }
            }

            if (records.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli sayıda okunabilir görüntü bulunamadı.");

            string? outDir = Path.GetDirectoryName(modelOutputPath);
            if (!string.IsNullOrWhiteSpace(outDir))
                Directory.CreateDirectory(outDir);

            IDataView rawData = _mlContext.Data.LoadFromEnumerable(records);
            IDataView shuffledData = _mlContext.Data.ShuffleRows(rawData, seed: 1);

            IDataView preparedData = _mlContext.Transforms.Conversion
                .MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: nameof(RawImageRecord.Label))
                .Fit(shuffledData)
                .Transform(shuffledData);

            var options = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = 3,
                BatchSize = 4,
                LearningRate = 0.01f
            };

            var pipeline = _mlContext.MulticlassClassification.Trainers
                .ImageClassification(options)
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: nameof(ImageModelOutput.PredictedLabel),
                    inputColumnName: "PredictedLabel"));

            ITransformer trainedModel = pipeline.Fit(preparedData);
            _mlContext.Model.Save(trainedModel, preparedData.Schema, modelOutputPath);
        }
    }
}