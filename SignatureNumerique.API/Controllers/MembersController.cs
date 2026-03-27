using Microsoft.AspNetCore.Mvc;
using SignatureNumerique.API.Models;
using SignatureNumerique.API.Services;

namespace SignatureNumerique.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly MemberService _memberService;
    private readonly PdfService _pdfService;

    public MembersController(MemberService memberService, PdfService pdfService)
    {
        _memberService = memberService;
        _pdfService = pdfService;
    }

    // GET: api/members
    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAll()
    {
        var members = await _memberService.GetAllAsync();
        return Ok(members);
    }

    // GET: api/members/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Member>> GetById(string id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member is null) return NotFound(new { message = "Membre introuvable." });
        return Ok(member);
    }

    // POST: api/members
    [HttpPost]
    public async Task<ActionResult<Member>> Create([FromBody] Member member)
    {
        if (string.IsNullOrWhiteSpace(member.FullName))
            return BadRequest(new { message = "Le nom complet est requis." });

        var created = await _memberService.CreateAsync(member);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/members/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Member member)
    {
        var existing = await _memberService.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Membre introuvable." });

        member.Id = id;
        await _memberService.UpdateAsync(id, member);
        return NoContent();
    }

    // DELETE: api/members/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _memberService.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Membre introuvable." });

        await _memberService.DeleteAsync(id);
        return NoContent();
    }

    // GET: api/members/export/pdf  ← Exporter TOUS les membres en PDF
    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportAllPdf()
    {
        var members = await _memberService.GetAllAsync();
        var pdfBytes = _pdfService.GenerateMemberListPdf(members);

        return File(pdfBytes, "application/pdf",
            $"signatures_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }

    // GET: api/members/{id}/pdf  ← Exporter UN membre en PDF
    [HttpGet("{id}/pdf")]
    public async Task<IActionResult> ExportMemberPdf(string id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member is null) return NotFound(new { message = "Membre introuvable." });

        var pdfBytes = _pdfService.GenerateSingleMemberPdf(member);

        return File(pdfBytes, "application/pdf",
            $"certificat_{member.FullName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf");
    }

    // GET: api/members/count
    [HttpGet("count")]
    public async Task<ActionResult<long>> GetCount()
    {
        var count = await _memberService.CountAsync();
        return Ok(count);
    }
}