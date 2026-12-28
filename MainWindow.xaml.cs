using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using PasswordGeneratorWpf.Models;
using PasswordGeneratorWpf.Services;

namespace PasswordGeneratorWpf;

public partial class MainWindow : Window
{
    private readonly PasswordGeneratorService _generatorService = new();
    private readonly ObservableCollection<string> _passwords = new();

    public MainWindow()
    {
        InitializeComponent();

        LengthComboBox.ItemsSource = Enumerable.Range(6, 59).ToArray();
        LengthComboBox.SelectedItem = 15;
        QuantityComboBox.ItemsSource = Enumerable.Range(1, 20).ToArray();
        QuantityComboBox.SelectedItem = 5;

        ResultsItemsControl.ItemsSource = _passwords;
        UpdateResultsVisibility();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorBanner.Visibility = Visibility.Collapsed;

        var options = new PasswordOptions
        {
            IncludeDigits = DigitsCheckBox.IsChecked == true,
            IncludeLowercase = LowercaseCheckBox.IsChecked == true,
            IncludeUppercase = UppercaseCheckBox.IsChecked == true,
            IncludeSpecial = SpecialCheckBox.IsChecked == true,
            ExcludeSimilar = ExcludeSimilarCheckBox.IsChecked == true
        };

        int length = Convert.ToInt32(LengthComboBox.SelectedItem);
        int quantity = Convert.ToInt32(QuantityComboBox.SelectedItem);

        GenerateButton.IsEnabled = false;

        try
        {
            IReadOnlyList<string> generatedPasswords = _generatorService.Generate(options, length, quantity);

            _passwords.Clear();
            foreach (string password in generatedPasswords)
            {
                _passwords.Add(password);
            }

            UpdateResultsVisibility();
        }
        catch (InvalidOperationException exception)
        {
            ShowError(exception.Message);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            ShowError(exception.Message);
        }
        finally
        {
            GenerateButton.IsEnabled = true;
        }
    }

    private void CopyPasswordButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string password)
        {
            return;
        }

        try
        {
            Clipboard.SetText(password);
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            ShowError("Le presse-papiers Windows est momentanément indisponible. Réessayez.");
            return;
        }

        button.Content = "Copié !";
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
        timer.Tick += (_, _) =>
        {
            button.Content = "Copier";
            timer.Stop();
        };
        timer.Start();
    }

    private void CopyAllButton_Click(object sender, RoutedEventArgs e)
    {
        if (_passwords.Count == 0)
        {
            return;
        }

        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, _passwords));
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            ShowError("Le presse-papiers Windows est momentanément indisponible. Réessayez.");
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        _passwords.Clear();
        ErrorBanner.Visibility = Visibility.Collapsed;
        UpdateResultsVisibility();
    }

    private void UpdateResultsVisibility()
    {
        bool hasPasswords = _passwords.Count > 0;
        EmptyResultsText.Visibility = hasPasswords ? Visibility.Collapsed : Visibility.Visible;
        ResultsScrollViewer.Visibility = hasPasswords ? Visibility.Visible : Visibility.Collapsed;
        CopyAllButton.IsEnabled = hasPasswords;
        ClearButton.IsEnabled = hasPasswords;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorBanner.Visibility = Visibility.Visible;
    }
}
