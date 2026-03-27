using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SignatureNumerique.API.Models;

public class Member
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("fullName")]
    public string FullName { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("role")]
    public string Role { get; set; } = string.Empty;

    [BsonElement("organization")]
    public string Organization { get; set; } = string.Empty;

    [BsonElement("signatureBase64")]
    public string SignatureBase64 { get; set; } = string.Empty; // Image PNG en base64

    [BsonElement("signedAt")]
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
}