using NetworkThreats.Models;

namespace NetworkThreats.Services;

public interface IThreatService
{
    Task<IEnumerable<ThreatDto>> GetAllThreatsAsync(int maxItems);

    Task<IEnumerable<ThreatCategoryDto>> GetCategoriesAsync();

    Task<ThreatDto> CreateThreatAsync(Threat threat);

    Task<ThreatCategoryDto> CreateCategoryAsync(
        ThreatCategory category);

    Task<IEnumerable<AttackExampleDto>>
        GetAttackExamplesAsync();

    Task<IEnumerable<MitigationMethodDto>>
        GetMitigationsAsync();
}