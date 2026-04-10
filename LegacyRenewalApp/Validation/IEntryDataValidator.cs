namespace LegacyRenewalApp.Validation;

public interface IEntryDataValidator
{
    void Validate(
        int customerId,
        string planCode,
        int seatCount,
        string paymentMethod);
}