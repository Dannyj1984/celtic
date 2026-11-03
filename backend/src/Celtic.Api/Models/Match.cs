namespace Celtic.Api.Models;

public class Match
{
    public Guid Id { get; set; }
    public Guid? SeasonId { get; set; }
    public Season? Season { get; set; }

    public Guid? TeamId { get; set; }
    public Team? Team { get; set; }

    public DateTime Date { get; set; }
    public string Opposition { get; set; } = string.Empty;
    public string? Location { get; set; }
    public int HalfDurationMinutes { get; set; } = 20;
    public string Format { get; set; } = "5v5";
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public string? MatchReport { get; set; }
    public bool IsPublished { get; set; }

    public Guid? PlayerOfTheMatchId { get; set; }
    public Player? PlayerOfTheMatch { get; set; }
    public Guid? PlayerOfTheMatch2Id { get; set; }
    public Player? PlayerOfTheMatch2 { get; set; }

    // Computed
    public string Result => GoalsFor > GoalsAgainst ? "Win"
        : GoalsFor < GoalsAgainst ? "Loss"
        : "Draw";

    // Navigation — link to Event (optional, a match can exist without a calendar event)
    public Guid? EventId { get; set; }
    public Event? Event { get; set; }

    public ICollection<MatchAppearance> Appearances { get; set; } = new List<MatchAppearance>();
}
