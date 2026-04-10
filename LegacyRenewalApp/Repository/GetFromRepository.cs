namespace LegacyRenewalApp.Repository;

public class GetFromRepository<K, O>
{
    public static O GetRecord(K key, BaseRepository<K, O> repository)
    {
        return repository.GetByKey(key);
    }
}