namespace AtendenteWhatssApp.Options;

public sealed class TwilioOptions
{
    public const string SectionName = "Twilio";

    public int MaxSendAttempts { get; init; } = 3;
}
