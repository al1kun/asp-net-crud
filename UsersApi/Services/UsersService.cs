using MongoDB.Driver;
using MongoDB.Bson;
using UsersApi.Models;

namespace UsersApi.Services;

public class UsersService
{
    private readonly IMongoCollection<User> _users;

    public UsersService(IMongoCollection<User> usersCollection)
    {
        _users = usersCollection;
    }

    public async Task<List<User>> GetAsync(
        string? name,
        bool? isDeleted,
        int page = 1,
        int pageSize = 20,
        string? sort = "-createdAt")
    {
        var deleted = isDeleted ?? false;

        var filter = Builders<User>.Filter.Eq(u => u.IsDeleted, deleted);

        if (!string.IsNullOrWhiteSpace(name))
        {
            var rx = new MongoDB.Bson.BsonRegularExpression(name, "i");
            var byFirst = Builders<User>.Filter.Regex(u => u.FirstName, rx);
            var bySecond = Builders<User>.Filter.Regex(u => u.SecondName, rx);
            filter &= Builders<User>.Filter.Or(byFirst, bySecond);
        }

        var find = _users.Find(filter);

        sort ??= "-createdAt";
        var desc = sort.StartsWith("-");
        var field = desc ? sort[1..] : sort;

        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    { "createdAt", "firstName", "secondName" };

        if (!allowed.Contains(field))
            field = "createdAt";

        var sortDef = desc
            ? Builders<User>.Sort.Descending(field)
            : Builders<User>.Sort.Ascending(field);

        find = find.Sort(sortDef);

        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;

        return await find
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(string id)
       => await _users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<User> CreateAsync(User u)
    {
        u.Id = null;
        u.CreatedAt = DateTime.UtcNow;
        if (u.Birthday.HasValue) u.Birthday = u.Birthday.Value.Date;
        await _users.InsertOneAsync(u);
        return u;
    }

    public async Task<bool> UpdateAsync(string id, Action<User> patch)
    {
        var user = await GetByIdAsync(id);
        if (user is null) return false;

        patch(user);
        var result = await _users.ReplaceOneAsync(u => u.Id == id, user);
        return result.ModifiedCount == 1;
    }

    public async Task<bool> SoftDeleteAsync(string id)
    {
        var update = Builders<User>.Update.Set(u => u.IsDeleted, true);
        var result = await _users.UpdateOneAsync(u => u.Id == id, update);
        return result.ModifiedCount == 1;
    }

    public async Task<bool> HardDeleteAsync(string id)
    {
        var result = await _users.DeleteOneAsync(u => u.Id == id);
        return result.DeletedCount == 1;
    }
}