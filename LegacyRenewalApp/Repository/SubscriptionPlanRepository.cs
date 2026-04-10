using System;
using System.Collections.Generic;

namespace LegacyRenewalApp.Repository
{
    public class SubscriptionPlanRepository : BaseRepository<string, SubscriptionPlan>
    {
        private static readonly Dictionary<string, SubscriptionPlan> _database = new Dictionary<string, SubscriptionPlan>
        {
            { "START", new SubscriptionPlan { Code = "START", Name = "Start", MonthlyPricePerSeat = 49m, SetupFee = 120m, IsEducationEligible = false } },
            { "PRO", new SubscriptionPlan { Code = "PRO", Name = "Professional", MonthlyPricePerSeat = 89m, SetupFee = 180m, IsEducationEligible = true } },
            { "ENTERPRISE", new SubscriptionPlan { Code = "ENTERPRISE", Name = "Enterprise", MonthlyPricePerSeat = 149m, SetupFee = 300m, IsEducationEligible = false } }
        };
        protected override Dictionary<string, SubscriptionPlan> Database => _database;

        protected override SubscriptionPlan Validate(string key)
        {
            string normalizedCode = key.ToUpperInvariant();
            if (!_database.ContainsKey(normalizedCode))
            {
                throw new ArgumentException($"Plan with code {key} does not exist");
            }
            return _database[normalizedCode];
        }
    }
}
