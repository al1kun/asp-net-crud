using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace UsersApi.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FirstName { get; set; } = default!;

    public string SecondName { get; set; } = default!;

    public DateTime? Birthday { get; set; }

    public bool IsDeleted { get; set; } = false;
}