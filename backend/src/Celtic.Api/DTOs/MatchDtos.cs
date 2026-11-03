using System.ComponentModel.DataAnnotations;

namespace Celtic.Api.DTOs;

public record MatchDto(
    Guid Id,
    Guid? SeasonId,
    string? SeasonName,
    DateTime Date,
    string Opposition,
    string? Location,
    int HalfDurationMinutes,
    int GoalsFor,
    int GoalsAgainst,
    string? MatchReport,
    bool IsPublished,
    string Result,
    Guid? EventId,
    Guid? PlayerOfTheMatchId = null,
    string? PlayerOfTheMatchName = null,
    Guid? PlayerOfTheMatch2Id = null,
    string? PlayerOfTheMatch2Name = null,
    Guid? TeamId = null,
    string? TeamName = null,
    string Format = "5v5"
);

public record CreateMatchRequest(
    Guid? SeasonId,
    [Required] DateTime Date,
    [Required] string Opposition,
    string? Location,
    string? Notes, // For the associated event
    Guid? TeamId = null,
    int HalfDurationMinutes = 20,
    string Format = "5v5"
);

public record UpdateMatchRequest(
    Guid? SeasonId,
    [Required] DateTime Date,
    [Required] string Opposition,
    string? Location,
    int GoalsFor,
    int GoalsAgainst,
    string? MatchReport,
    bool IsPublished,
    Guid? PlayerOfTheMatchId = null,
    Guid? PlayerOfTheMatch2Id = null,
    Guid? TeamId = null,
    int HalfDurationMinutes = 20,
    string Format = "5v5"
);
