namespace Domain.Contacts
{
    public interface IDataSeeding
    {
        Task SeedDataAsync();//Implementation in Database
        Task SeedIdentityDataAsync();
    }
}
