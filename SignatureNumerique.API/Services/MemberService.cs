using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SignatureNumerique.API.Models;

namespace SignatureNumerique.API.Services;

public class MemberService
{
    private readonly IMongoCollection<Member> _members;

    public MemberService(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _members = database.GetCollection<Member>(settings.Value.MembersCollection);
    }

    public async Task<List<Member>> GetAllAsync() =>
        await _members.Find(_ => true).SortByDescending(m => m.SignedAt).ToListAsync();

    public async Task<Member?> GetByIdAsync(string id) =>
        await _members.Find(m => m.Id == id).FirstOrDefaultAsync();

    public async Task<Member> CreateAsync(Member member)
    {
        member.SignedAt = DateTime.UtcNow;
        await _members.InsertOneAsync(member);
        return member;
    }

    public async Task UpdateAsync(string id, Member updatedMember) =>
        await _members.ReplaceOneAsync(m => m.Id == id, updatedMember);

    public async Task DeleteAsync(string id) =>
        await _members.DeleteOneAsync(m => m.Id == id);

    public async Task<long> CountAsync() =>
        await _members.CountDocumentsAsync(_ => true);
}