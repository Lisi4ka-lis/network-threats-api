using Microsoft.EntityFrameworkCore;
using NetworkThreats.Data;
using NetworkThreats.Models;

namespace NetworkThreats.Services;

public class ThreatService : IThreatService
{
    private readonly ThreatsContext _db;

    public ThreatService(ThreatsContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<ThreatDto>>
        GetAllThreatsAsync(int maxItems)
    {
        return await _db.Threats
            .Include(t => t.Category)
            .Take(maxItems)
            .Select(t => new ThreatDto(
                t.Id,
                t.Name,
                t.Category.Name,
                t.ShortDescription,
                t.Severity,
                t.AttackVector,
                t.FirstDetectedYear
            ))
            .ToListAsync();
    }

    public async Task<IEnumerable<ThreatCategoryDto>>
        GetCategoriesAsync()
    {
        return await _db.ThreatCategories
            .Select(c => new ThreatCategoryDto(
                c.Id,
                c.Name,
                c.Description,
                c.Threats.Count
            ))
            .ToListAsync();
    }

    public async Task<ThreatDto>
        CreateThreatAsync(Threat threat)
    {
        _db.Threats.Add(threat);

        await _db.SaveChangesAsync();

        await _db.Entry(threat)
            .Reference(t => t.Category)
            .LoadAsync();

        return new ThreatDto(
            threat.Id,
            threat.Name,
            threat.Category.Name,
            threat.ShortDescription,
            threat.Severity,
            threat.AttackVector,
            threat.FirstDetectedYear
        );
    }

    public async Task<ThreatCategoryDto>
        CreateCategoryAsync(ThreatCategory category)
    {
        _db.ThreatCategories.Add(category);

        await _db.SaveChangesAsync();

        return new ThreatCategoryDto(
            category.Id,
            category.Name,
            category.Description,
            0
        );
    }

    public async Task<IEnumerable<AttackExampleDto>>
        GetAttackExamplesAsync()
    {
        return await _db.AttackExamples
            .Include(a => a.Threat)
            .Select(a => new AttackExampleDto(
                a.Id,
                a.Name,
                a.Threat.Name,
                a.Year,
                a.ImpactEstimate,
                a.UrlReference
            ))
            .ToListAsync();
    }

    public async Task<IEnumerable<MitigationMethodDto>>
        GetMitigationsAsync()
    {
        return await _db.MitigationMethods
            .Select(m => new MitigationMethodDto(
                m.Id,
                m.Name,
                m.Type,
                m.ShortDescription
            ))
            .ToListAsync();
    }
}