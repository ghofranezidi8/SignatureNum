using System.Net.Http.Json;
using SignatureNumerique.Frontend.Models;

namespace SignatureNumerique.Frontend.Services;

public class MemberApiService
{
    private readonly HttpClient _httpClient;

    public MemberApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MemberDto>> GetAllMembersAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<MemberDto>>("api/members");
        return result ?? new();
    }

    public async Task<MemberDto?> GetMemberByIdAsync(string id)
        => await _httpClient.GetFromJsonAsync<MemberDto>($"api/members/{id}");

    public async Task<MemberDto?> CreateMemberAsync(MemberDto member)
    {
        var response = await _httpClient.PostAsJsonAsync("api/members", member);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<MemberDto>()
            : null;
    }

    public async Task<bool> UpdateMemberAsync(string id, MemberDto member)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/members/{id}", member);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteMemberAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"api/members/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<byte[]?> ExportAllPdfAsync()
    {
        var response = await _httpClient.GetAsync("api/members/export/pdf");
        return response.IsSuccessStatusCode
            ? await response.Content.ReadAsByteArrayAsync()
            : null;
    }

    public async Task<byte[]?> ExportMemberPdfAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/members/{id}/pdf");
        return response.IsSuccessStatusCode
            ? await response.Content.ReadAsByteArrayAsync()
            : null;
    }
}