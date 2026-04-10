using System;
using System.Collections.Generic;

namespace LegacyRenewalApp.Repository;

public class SegmentRepository : BaseRepository<string, SegmentDiscount>
{
    private static readonly Dictionary<string, SegmentDiscount> _database = new Dictionary<string, SegmentDiscount>
    {
        { "Silver", new SegmentDiscount() { Amount = 0.05m, Note = "silver discount; "} },
        { "Gold", new SegmentDiscount() { Amount = 0.05m, Note = "gold discount; "} },
        { "Platinum", new SegmentDiscount() { Amount = 0.05m, Note = "platinum discount; "} },
        { "Education", new SegmentDiscount() { Amount = 0.05m, Note = "education discount; "} }
    };
    protected override Dictionary<string, SegmentDiscount> Database => _database;
    protected override SegmentDiscount Validate(string key)
    {
        string normalizedCode = key.ToUpperInvariant();
        if (!_database.ContainsKey(normalizedCode))
        {
            return new SegmentDiscount() { Amount = 0m, Note = string.Empty };
        }
        return _database[normalizedCode];
    }
}