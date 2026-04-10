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

    private bool StringValidator(String str)
    {
        return string.IsNullOrWhiteSpace(str);
    }

    private bool IntValidator(int num)
    {
        return num <= 0;
    }
}