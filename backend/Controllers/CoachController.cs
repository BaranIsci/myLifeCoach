using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NippardCoach.Api.Data;
using NippardCoach.Api.Services;

namespace NippardCoach.Api.Controllers;

[ApiController]
[Route("api/coach")]
public class CoachController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IGeminiService _gemini;

    public CoachController(AppDbContext db, IGeminiService gemini)
    {
        _db = db;
        _gemini = gemini;
    }

    public record AskRequest(string Question);
    public record AskResponse(string Answer);

    [HttpPost("ask")]
    public async Task<ActionResult<AskResponse>> Ask([FromBody] AskRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("question alanı boş olamaz.");
        }

        var words = request.Question
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var allChunks = await _db.KnowledgeChunks.ToListAsync(ct);

        var relevantChunks = allChunks
            .Where(c => words.Any(w =>
                c.Topic.Contains(w, StringComparison.OrdinalIgnoreCase) ||
                c.Content.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .Take(3)
            .ToList();

        var context = string.Join("\n\n", relevantChunks.Select(c => $"[{c.Source}] {c.Content}"));

        var answer = await _gemini.AskAsync(request.Question, context, ct);
        return Ok(new AskResponse(answer));
    }
}
