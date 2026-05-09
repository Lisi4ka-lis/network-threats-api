namespace NetworkThreats.Models;

public record ThreatDto(
    int Id,
    string Name,
    string Category,
    string Description,
    string Severity,
    string? AttackVector,
    int? FirstDetectedYear
);

public record ThreatCategoryDto(
    int Id,
    string Name,
    string? Description,
    int ThreatsCount
);

public record AttackExampleDto(
    int Id,
    string Name,
    string ThreatName,
    int? Year,
    string? ImpactEstimate,
    string? UrlReference
);

public record MitigationMethodDto(
    int Id,
    string Name,
    string Type,
    string? ShortDescription
);

public record ThreatResponse(
    string AppName,
    string Version,
    int TotalCount,
    IEnumerable<ThreatDto> Items
);