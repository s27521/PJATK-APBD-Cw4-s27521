using System;

namespace LegacyRenewalApp.Validation;

public class EntryDataValidator : IEntryDataValidator
{
    public void Validate(int customerId, string planCode, int seatCount, string paymentMethod)
    {
        if (IntValidator(customerId))
        {
            throw new ArgumentException("Customer id must be positive");
        }

        if (StringValidator(planCode))
        {
            throw new ArgumentException("Plan code is required");
        }

        if (IntValidator(seatCount))
        {
            throw new ArgumentException("Seat count must be positive");
        }

        if (StringValidator(paymentMethod))
        {
            throw new ArgumentException("Payment method is required");
        }
    }

    public string Normalize(string str)
    {
        return str.Trim().ToLowerInvariant();
    }

    private static bool StringValidator(string str)
    {
        return string.IsNullOrWhiteSpace(str);
    }

    private static bool IntValidator(int num)
    {
        return num <= 0;
    }
}