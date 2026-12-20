using System.Diagnostics;
namespace Feedback.Core;
public sealed class AnalysisService : IDisposable
{
    private readonly string assets;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private TextFeatures? features;
    private IScorer? onnx;
    private IScorer? mlNet;
    private bool disposed;
    public AnalysisService(string assetsFolder) => assets = assetsFolder;
    private IScorer GetScorer(EngineKind kind)
    {
        string path = Path.Combine(assets, "Sentiment.onnx");
        if (kind == EngineKind.OnnxRuntime) return onnx ??= new OnnxScorer(path);
        return mlNet ??= new MlNetScorer(path);
    }
    public async Task<List<PredictionRecord>> AnalyzeAsync(string[] texts, EngineKind kind,
        bool observationMode, IProgress<WorkProgress>? progress, CancellationToken token)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (texts is null || texts.Length == 0)
            throw new ArgumentException("Набор отзывов для анализа не может быть пустым.", nameof(texts));

        token.ThrowIfCancellationRequested();

        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            return await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();
                features ??= new TextFeatures(Path.Combine(assets, "Vocabulary.json"));
                IScorer scorer = GetScorer(kind);
                string engineName = kind == EngineKind.OnnxRuntime ? "ONNX Runtime" : "ML.NET";
                var results = new List<PredictionRecord>(texts.Length);

                for (int i = 0; i < texts.Length; i++)
                {
                    token.ThrowIfCancellationRequested();

                    string rawText = texts[i];
                    PreparedText prepared = features.Prepare(rawText);

                    Stopwatch watch = Stopwatch.StartNew();
                    float p = scorer.Predict(prepared.Features);
                    watch.Stop();

                    token.ThrowIfCancellationRequested();

                    if (!float.IsFinite(p) || p < 0f || p > 1f)
                        throw new InvalidDataException($"Модель вернула некорректную вероятность: {p}.");

                    results.Add(new PredictionRecord
                    {
                        Text = rawText,
                        Normalized = prepared.Normalized,
                        KnownWords = string.Join(", ", prepared.KnownWords),
                        Engine = engineName,
                        Label = p >= 0.5f ? "Позитив" : "Негатив",
                        PositiveProbability = p,
                        InferenceMilliseconds = watch.Elapsed.TotalMilliseconds
                    });

                    progress?.Report(new WorkProgress { Done = i + 1, Total = texts.Length });

                    if (observationMode)
                    {
                        token.WaitHandle.WaitOne(100);
                        token.ThrowIfCancellationRequested();
                    }
                }

                token.ThrowIfCancellationRequested();
                return results;
            }, token).ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }
    // Вызывать только после завершения ожидаемой операции.
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        onnx?.Dispose(); mlNet?.Dispose(); gate.Dispose();
    }
}
