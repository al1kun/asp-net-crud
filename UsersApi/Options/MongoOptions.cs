namespace UsersApi.Options;

public class MongoOptions
{
    public string ConnectionString { get; set; } = default!;
    public string DatabaseName { get; set; } = default!;
    public string UsersCollectionName { get; set; } = "users";
}