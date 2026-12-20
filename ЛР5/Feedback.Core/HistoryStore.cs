using System.Text.Json;
namespace Feedback.Core;
public sealed class HistoryStore
{
    private readonly string path;
    public HistoryStore(string historyPath) => path = historyPath;
    public static void Validate(List<PredictionRecord>? rows)
    {
        if (rows is null) throw new InvalidDataException("В истории отсутствует список.");
        foreach (PredictionRecord? row in rows)
        {
            if (row is null || string.IsNullOrWhiteSpace(row.Text)
                || (row.Engine != "ONNX Runtime" && row.Engine != "ML.NET")
                || !float.IsFinite(row.PositiveProbability)
                || row.PositiveProbability < 0 || row.PositiveProbability > 1
                || !double.IsFinite(row.InferenceMilliseconds) || row.InferenceMilliseconds < 0
                || row.Label != (row.PositiveProbability >= 0.5f ? "Позитив" : "Негатив"))
                throw new InvalidDataException("В истории есть неверная запись.");
        }
    }
    public async Task<List<PredictionRecord>> LoadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(path))
            return new List<PredictionRecord>();

        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        List<PredictionRecord>? loaded = await JsonSerializer.DeserializeAsync<List<PredictionRecord>>(
            stream, cancellationToken: token).ConfigureAwait(false);
        Validate(loaded);
        return loaded!;
    }
    public async Task SaveAsync(List<PredictionRecord> snapshot, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Validate(snapshot);

        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string tempPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var options = new JsonSerializerOptions { WriteIndented = true };

        try
        {
            await using (var stream = new FileStream(
                tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096,
                FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, snapshot, options, token).ConfigureAwait(false);
            }

            token.ThrowIfCancellationRequested();
            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); }
                catch { }
            }
        }
    }
}
