using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace VatCalculator.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public record OperationOption(string Key, string Display);

    private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("ru-RU");

    [ObservableProperty]
    private string? amountInput;

    public ObservableCollection<decimal> Rates { get; } = new([0.05m, 0.07m, 0.20m, 0.22m]);

    [ObservableProperty]
    private decimal selectedRate = 0.20m;

    public ObservableCollection<OperationOption> Operations { get; } = new([
        new OperationOption("add", "Начислить НДС (к сумме)"),
        new OperationOption("extract", "Выделить НДС (из суммы)")
    ]);

    [ObservableProperty]
    private OperationOption selectedOperationOption;

    [ObservableProperty]
    private decimal netAmount;

    [ObservableProperty]
    private decimal vatAmount;

    [ObservableProperty]
    private decimal grossAmount;

    [ObservableProperty]
    private string? errorMessage;

    public ICommand CalculateCommand { get; }

    public MainWindowViewModel()
    {
        selectedOperationOption = Operations[0];
        CalculateCommand = new RelayCommand(Calculate);
    }

    private void Calculate()
    {
        ErrorMessage = null;
        if (!TryParseAmount(AmountInput, out var amount))
        {
            ErrorMessage = "Некорректная сумма";
            return;
        }

        if (SelectedRate <= 0)
        {
            ErrorMessage = "Выберите ставку НДС";
            return;
        }

        var rate = SelectedRate;
        var operation = SelectedOperationOption.Key;

        if (operation == "add")
        {
            // amount is net; add VAT
            var vat = Round(amount * rate);
            var gross = Round(amount + vat);
            NetAmount = Round(amount);
            VatAmount = vat;
            GrossAmount = gross;
        }
        else
        {
            // amount is gross; extract VAT
            var net = Round(amount / (1 + rate));
            var vat = Round(amount - net);
            NetAmount = net;
            VatAmount = vat;
            GrossAmount = Round(amount);
        }
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private bool TryParseAmount(string? input, out decimal amount)
    {
        // Allow both comma and dot as decimal separators
        amount = 0m;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var normalized = input.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount >= 0m;
    }
}
