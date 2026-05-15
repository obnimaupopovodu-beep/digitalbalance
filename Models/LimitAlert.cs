namespace DigitalBalance.Models;

public sealed class LimitAlert
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Suggestion { get; init; } = string.Empty;
    public int RewardCoins { get; init; }
}
