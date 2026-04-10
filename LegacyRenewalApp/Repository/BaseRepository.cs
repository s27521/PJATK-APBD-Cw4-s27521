using System;
using System.Collections.Generic;
using System.Threading;

namespace LegacyRenewalApp.Repository;

public abstract class BaseRepository<K, O>
{
    protected abstract Dictionary<K,O> Database { get; }
    public O GetByKey(K key)
    {
        int randomWaitTime = new Random().Next(500);
        Thread.Sleep(randomWaitTime);
        Contains(key);
        return Database[key];
    }

    protected abstract void Contains(K key);
}