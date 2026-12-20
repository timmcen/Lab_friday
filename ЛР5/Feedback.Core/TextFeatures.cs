using System.Text.Json;
using System.Text.RegularExpressions;
namespace Feedback.Core;
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string vocabularyPath)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(vocabularyPath))
            ?? throw new InvalidDataException("Словарь отсутствует.");
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct(StringComparer.Ordinal).Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь не соответствует подготовленной модели.");
    }
    public PreparedText Prepare(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Введите текст отзыва.", nameof(text));

        string lowered = text.ToLowerInvariant().Replace('ё', 'е').Trim();
        string[] words = Regex.Matches(lowered, "[a-zа-я]+")
            .Select(match => match.Value)
            .ToArray();

        var wordSet = new HashSet<string>(words, StringComparer.Ordinal);
        float[] features = new float[vocabulary.Length];
        var knownWords = new List<string>();

        for (int i = 0; i < vocabulary.Length; i++)
        {
            if (wordSet.Contains(vocabulary[i]))
            {
                features[i] = 1f;
                knownWords.Add(vocabulary[i]);
            }
        }

        if (knownWords.Count == 0)
            throw new ArgumentException("В отзыве нет известных модели слов.", nameof(text));

        return new PreparedText
        {
            Normalized = lowered,
            Words = words,
            KnownWords = knownWords.ToArray(),
            Features = features
        };
    }
}
