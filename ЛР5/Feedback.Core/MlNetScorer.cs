using Microsoft.ML;
using Microsoft.ML.Data;
namespace Feedback.Core;
public class ModelInput
{
    [ColumnName(ModelSchema.InputName), VectorType(ModelSchema.FeatureCount)]
    public float[] Features { get; set; } = new float[ModelSchema.FeatureCount];
}
public class ModelOutput
{
    [ColumnName(ModelSchema.OutputName), VectorType(1)]
    public float[] Probability { get; set; } = [];
}
public sealed class MlNetScorer : IScorer
{
    private readonly PredictionEngine<ModelInput, ModelOutput> predictor;
    public MlNetScorer(string modelPath)
    {
        MLContext context = new MLContext();
        IDataView schema = context.Data.LoadFromEnumerable(new[] { new ModelInput() });
        var pipeline = context.Transforms.ApplyOnnxModel(
            outputColumnName: ModelSchema.OutputName,
            inputColumnName: ModelSchema.InputName, modelFile: modelPath);
        // Fit здесь связывает схему с уже обученной моделью, не обучает веса.
        var transformer = pipeline.Fit(schema);
        predictor = context.Model.CreatePredictionEngine<ModelInput, ModelOutput>(transformer);
    }
    public float Predict(float[] features)
    {
        if (features is null)
            throw new ArgumentNullException(nameof(features));
        if (features.Length != ModelSchema.FeatureCount)
            throw new ArgumentException($"Ожидается ровно {ModelSchema.FeatureCount} признаков.", nameof(features));

        var input = new ModelInput { Features = features };
        ModelOutput output = predictor.Predict(input);
        if (output.Probability is null || output.Probability.Length != 1)
            throw new InvalidDataException("Выход модели ML.NET не содержит ровно одно значение.");

        return output.Probability[0];
    }
    public void Dispose() => predictor.Dispose();
}
