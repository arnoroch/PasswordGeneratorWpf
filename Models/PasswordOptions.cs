namespace PasswordGeneratorWpf.Models;

public sealed class PasswordOptions
{
    public const string Digits = "0123456789";
    public const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    public const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string Special = "~!@#$%^&*()-_=+[]{};:,.<>/?";

    public bool IncludeDigits { get; set; } = true;
    public bool IncludeLowercase { get; set; } = true;
    public bool IncludeUppercase { get; set; } = true;
    public bool IncludeSpecial { get; set; } = false;
    public bool ExcludeSimilar { get; set; } = true;
}
