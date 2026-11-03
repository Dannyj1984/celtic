namespace Celtic.Api.Models;

public class SigningFeePayment
{
    public Guid Id { get; set; }

    public Guid PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public Guid SeasonId { get; set; }
    public Season Season { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime PaidDate { get; set; }
    public string Method { get; set; } = "BankTransfer"; // BankTransfer, Cash, StandingOrder, Other
    public string? Notes { get; set; }
}
