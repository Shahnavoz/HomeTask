using System.Reflection.Metadata;

static class CurrencyConverter
{
    public static string USD;
    public static string EUR;
    public static string UZS;

    public static string ConvertUsdToEur(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V EUR: {amount * 0.92}";
    }
    public static string ConvertEurToUsd(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V USD: {amount * 1.17}";
    }
    public static string ConvertUsdToUzs(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V ESZ: {amount * 12136.29}";
    }
    public static string ConvertUzsToUsd(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V EUR: {amount * 0.082}";
    }
    public static string ConvertEurToUzs(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V ESZ: {amount * 1.17}";
    }
    public static string ConvertUzsToEur(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V EUR: {amount * 0.85}";
    }
    public static string ConvertCustom(double amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException();
        }
        return $"V Custom: {amount}";
    }
}