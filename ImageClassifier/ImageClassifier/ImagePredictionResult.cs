using System.Collections.Generic;

namespace ImageClassifier
{
    public class ImagePredictionResult
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public Dictionary<string, float> AllScores { get; set; } = new Dictionary<string, float>();

        public string ConfidencePercentText => $"%{Confidence * 100:0.0}";
    }
}