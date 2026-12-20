using System.Text.Json.Serialization;
namespace Feedback.Core;
public static class ModelSchema
{
    // Ровно 79 слов в Vocabulary, столько же столбцов у подготовленной модели.
    public const int FeatureCount = 79;
    public const string InputName = "features";
    public const string OutputName = "probability";
}
public enum EngineKind { OnnxRuntime, MlNet }
public class PreparedText
{
    public string Normalized { get; set; } = "";
    public string[] Words { get; set; } = [];
    public string[] KnownWords { get; set; } = [];
    public float[] Features { get; set; } = [];
}
public class PredictionRecord
{
    public string Text { get; set; } = "";
    public string Normalized { get; set; } = "";
    public string KnownWords { get; set; } = "";
    public string Engine { get; set; } = "";
    public string Label { get; set; } = "";
    public float PositiveProbability { get; set; }
    public double InferenceMilliseconds { get; set; }
    [JsonIgnore] public float Confidence => Math.Max(PositiveProbability, 1 - PositiveProbability);
    [JsonIgnore] public string Summary => $"{Label}, уверенность {Confidence:P1}, {InferenceMilliseconds:F4} мс, {Engine}";
}
public class Sample
{
    public string Text { get; set; } = "";
    public string Expected { get; set; } = "";
    public float PositiveProbability { get; set; }
}
public class WorkProgress
{
    public int Done { get; set; }
    public int Total { get; set; }
    // 100 переводит долю обработанных отзывов в проценты.
    public int Percent => Total == 0 ? 0 : (int)(100L * Done / Total);
}
public interface IScorer : IDisposable
{
    float Predict(float[] features);
}
