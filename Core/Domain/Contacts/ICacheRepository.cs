namespace Domain.Contacts
{
    public interface ICacheRepository
    {
        //Get ==> Already cached [return data] ==> response cache
        Task<string?> GetAsync(string key);

        //Set ==> No caching happen [first time to call end point] ==> Apply caching
        Task SetAsync(string key, object value, TimeSpan duration);
    }
}
