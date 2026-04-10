namespace LegacyRenewalApp.DiscountStrategy;

public interface IDiscountStrategy
{
    decimal CalculateDiscount(decimal baseAmount);
    string Notes();
}

public class SilverDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.05m;
    }

    public string Notes()
    {
        return "silver discount; ";
    }
}

public class GoldDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.10m;
    }

    public string Notes()
    {
        return "gold discount; ";
    }
}

public class PlatinumDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.15m;
    }

    public string Notes()
    {
        return "platinum discount; ";
    }
}

public class EducationDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal baseAmount)
    {
        return baseAmount * 0.20m;
    }

    public string Notes()
    {
        return "education discount; ";
    }
}

