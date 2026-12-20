using Feedback.Core;
using System.Text.Json;
string assets = Path.Combine(AppContext.BaseDirectory, "Assets");
string temp = Path.Combine(Path.GetTempPath(), "FeedbackChecks-" + Guid.NewGuid());
Directory.CreateDirectory(temp);
int passed = 0, failed = 0;
async Task Check(string name, Func<Task> test)
{
    try { await test(); Console.WriteLine("ПРОЙДЕНО: " + name); passed++; }
    catch (Exception e) { Console.WriteLine("ОШИБКА: " + name + ": " + e.Message); failed++; }
}
void Assert(bool value, string text) { if (!value) throw new Exception(text); }
async Task Throws<T>(Func<Task> action) where T : Exception
{
    try { await action(); } catch (T) { return; }
    throw new Exception("Ожидался отказ " + typeof(T).Name);
}
Task Done(Action action) { action(); return Task.CompletedTask; }
try
{
    TextFeatures f = new TextFeatures(Path.Combine(assets, "Vocabulary.json"));
    await Check("79 признаков", () => Done(() => Assert(f.Prepare("управление удобное").Features.Length == 79, "Размер")));
    await Check("Регистр и пунктуация", () => Done(() => Assert(f.Prepare("УПРАВЛЕНИЕ, УДОБНОЕ!").Features.SequenceEqual(f.Prepare("управление удобное").Features), "Разные векторы")));
    await Check("Е и Ё", () => Done(() => Assert(f.Prepare("заезд прошёл отлично").Features.SequenceEqual(f.Prepare("заезд прошел отлично").Features), "Разные векторы")));
    await Check("Повтор слова не меняет признак", () => Done(() => Assert(f.Prepare("удобное удобное").Features.SequenceEqual(f.Prepare("удобное").Features), "Подсчитана частота")));
    await Check("Пустой ввод", () => Throws<ArgumentException>(() => Done(() => f.Prepare("  "))));
    await Check("Незнакомый ввод", () => Throws<ArgumentException>(() => Done(() => f.Prepare("абракадабра"))));
    await Check("Повреждённая модель", () => Throws<Exception>(() => Done(() => { using var s = new OnnxScorer(Path.Combine(assets, "BrokenModel.onnx")); })));
    List<Sample> samples = JsonSerializer.Deserialize<List<Sample>>(File.ReadAllText(Path.Combine(assets, "Checks.json")))!;
    using var onnx = new OnnxScorer(Path.Combine(assets, "Sentiment.onnx"));
    using var ml = new MlNetScorer(Path.Combine(assets, "Sentiment.onnx"));
    // Допуск учитывает округление float, а не разрешает менять решение модели.
    const float tolerance = 0.00001f;
    for (int i = 0; i < samples.Count; i++)
    {
        Sample sample = samples[i];
        await Check($"Два средства, отзыв {i + 1}", () => Done(() =>
        {
            float[] vector = f.Prepare(sample.Text).Features;
            float a = onnx.Predict(vector), b = ml.Predict(vector);
            Assert(Math.Abs(a - b) < tolerance, "Выходы различаются");
            Assert(Math.Abs(a - sample.PositiveProbability) < tolerance, "Модель отличается от исходной");
            Assert((a >= .5f ? "Позитив" : "Негатив") == sample.Expected, "Неверный класс");
        }));
    }
    using var service = new AnalysisService(assets);
    await Check("Пустой набор", () => Throws<ArgumentException>(() => service.AnalyzeAsync([], EngineKind.OnnxRuntime, false, null, CancellationToken.None)));
    await Check("Отмена до начала", async () =>
    { using var cts = new CancellationTokenSource(); cts.Cancel(); await Throws<OperationCanceledException>(() => service.AnalyzeAsync(["удобное"], EngineKind.OnnxRuntime, false, null, cts.Token)); });
    await Check("Отмена между отзывами", async () =>
    {
        using var cts = new CancellationTokenSource();
        await Throws<OperationCanceledException>(() => service.AnalyzeAsync(samples.Select(s => s.Text).ToArray(),
            EngineKind.OnnxRuntime, true, new InlineProgress(p => { if (p.Done == 1) cts.Cancel(); }), cts.Token));
    });
    List<PredictionRecord> rows = await service.AnalyzeAsync(["удобное", "неудобное"], EngineKind.OnnxRuntime, false, null, CancellationToken.None);
    HistoryStore store = new HistoryStore(Path.Combine(temp, "history.json"));
    await Check("Первое чтение", async () => Assert((await store.LoadAsync(CancellationToken.None)).Count == 0, "Непустая история"));
    await Check("Сохранение и чтение", async () => { await store.SaveAsync(rows, CancellationToken.None); var loaded = await store.LoadAsync(CancellationToken.None); Assert(loaded.Count == 2 && loaded[0].Text == rows[0].Text, "Потеря результата"); });
    await Check("Отмена сохранения", async () => { using var cts = new CancellationTokenSource(); cts.Cancel(); await Throws<OperationCanceledException>(() => store.SaveAsync([], cts.Token)); Assert((await store.LoadAsync(CancellationToken.None)).Count == 2, "Старые данные испорчены"); });
    await Check("Пустая история", async () => { await store.SaveAsync([], CancellationToken.None); Assert((await store.LoadAsync(CancellationToken.None)).Count == 0, "Неверный пустой список"); });
    await Check("Неверная вероятность", () => Throws<InvalidDataException>(() => Done(() => HistoryStore.Validate([new PredictionRecord { Text = "a", Engine = "ML.NET", PositiveProbability = 2, Label = "Позитив" }]))));
    await Check("Повреждённая история", async () => { await File.WriteAllTextAsync(Path.Combine(temp, "history.json"), "{broken"); await Throws<JsonException>(() => store.LoadAsync(CancellationToken.None)); });
    await Check("Повторный запуск после отмены", async () => Assert((await service.AnalyzeAsync(["удобное"], EngineKind.MlNet, false, null, CancellationToken.None)).Count == 1, "Повтор не выполнен"));
}
finally { try { Directory.Delete(temp, true); } catch (IOException) { } }
Console.WriteLine($"Всего: {passed + failed}, пройдено: {passed}, ошибок: {failed}");
return failed == 0 ? 0 : 1;
sealed class InlineProgress(Action<WorkProgress> callback) : IProgress<WorkProgress>
{ public void Report(WorkProgress value) => callback(value); }
