using System.Security.Cryptography;
using PasswordGeneratorWpf.Models;

namespace PasswordGeneratorWpf.Services;

public sealed class PasswordGeneratorService
{
    private static readonly HashSet<char> SimilarCharacters = new() { '0', 'O', 'I', '1', 'l' };

    public IReadOnlyList<string> Generate(PasswordOptions options, int length, int quantity)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "La longueur doit être supérieure à zéro.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "La quantité doit être supérieure à zéro.");
        }

        List<string> categories = BuildCategories(options);

        if (categories.Count == 0)
        {
            throw new InvalidOperationException(
                "Sélectionnez au moins une catégorie de caractères (chiffres, minuscules, majuscules ou spéciaux).");
        }

        if (length < categories.Count)
        {
            throw new InvalidOperationException(
                $"La longueur demandée ({length}) est inférieure au nombre de catégories actives ({categories.Count}). " +
                "Augmentez la longueur pour garantir au moins un caractère de chaque catégorie.");
        }

        char[] pool = categories
            .SelectMany(category => category)
            .Distinct()
            .ToArray();

        if (pool.Length == 0)
        {
            throw new InvalidOperationException(
                "Le jeu de caractères est vide après application des options. Modifiez les options de génération.");
        }

        var passwords = new List<string>(quantity);

        for (int index = 0; index < quantity; index++)
        {
            passwords.Add(GeneratePassword(categories, pool, length));
        }

        return passwords;
    }

    private static List<string> BuildCategories(PasswordOptions options)
    {
        var categories = new List<string>();

        AddCategory(categories, options.IncludeDigits, PasswordOptions.Digits, options.ExcludeSimilar, "chiffres");
        AddCategory(categories, options.IncludeLowercase, PasswordOptions.Lowercase, options.ExcludeSimilar, "minuscules");
        AddCategory(categories, options.IncludeUppercase, PasswordOptions.Uppercase, options.ExcludeSimilar, "majuscules");
        AddCategory(categories, options.IncludeSpecial, PasswordOptions.Special, options.ExcludeSimilar, "caractères spéciaux");

        return categories;
    }

    private static void AddCategory(
        ICollection<string> categories,
        bool included,
        string characterSet,
        bool excludeSimilar,
        string categoryName)
    {
        if (!included)
        {
            return;
        }

        string filteredSet = excludeSimilar
            ? new string(characterSet.Where(character => !SimilarCharacters.Contains(character)).ToArray())
            : characterSet;

        if (filteredSet.Length == 0)
        {
            throw new InvalidOperationException(
                $"La catégorie « {categoryName} » est vide après exclusion des caractères similaires. " +
                "Désactivez cette catégorie ou l’exclusion.");
        }

        categories.Add(filteredSet);
    }

    private static string GeneratePassword(IReadOnlyList<string> categories, IReadOnlyList<char> pool, int length)
    {
        var characters = new char[length];
        int position = 0;

        foreach (string category in categories)
        {
            characters[position] = category[RandomNumberGenerator.GetInt32(category.Length)];
            position++;
        }

        while (position < length)
        {
            characters[position] = pool[RandomNumberGenerator.GetInt32(pool.Count)];
            position++;
        }

        for (int index = characters.Length - 1; index > 0; index--)
        {
            int otherIndex = RandomNumberGenerator.GetInt32(0, index + 1);
            (characters[index], characters[otherIndex]) = (characters[otherIndex], characters[index]);
        }

        return new string(characters);
    }
}
