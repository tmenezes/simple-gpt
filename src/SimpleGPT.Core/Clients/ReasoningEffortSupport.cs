namespace SimpleGPT.Core.Clients;

/// <summary>Reasoning effort rules taken from the OpenAI model pages.</summary>
internal static class ReasoningEffortSupport
{
    private static readonly GptReasoningEffort[] AllEfforts = Enum.GetValues<GptReasoningEffort>();
    private static readonly GptReasoningEffort[] AllExceptNone = AllEfforts.Where(e => e != GptReasoningEffort.None).ToArray();

    private static readonly Dictionary<string, GptReasoningEffort[]> DocumentedEfforts = new()
    {
        [Shared.ModelNames.Gpt6_3Astra] = AllExceptNone,
        [Shared.ModelNames.Gpt6_1Sol]   = AllExceptNone,
        [Shared.ModelNames.Gpt6_1Terra] = AllEfforts,
        [Shared.ModelNames.Gpt6Astra]   = AllExceptNone,
        [Shared.ModelNames.Gpt6Sol]     = AllEfforts,
        [Shared.ModelNames.Gpt6Luna]    = AllEfforts
    };

    // documented as rejecting "none", but without a full list of supported values
    private static readonly string[] ModelsRejectingNone = { Shared.ModelNames.Gpt6_2Sol, Shared.ModelNames.Gpt6_2Astra };

    /// <summary>Throws when the model is known not to support the effort. Unknown models are left for the API to validate.</summary>
    public static void Validate(string modelName, GptReasoningEffort? effort)
    {
        if (effort is not { } value)
            return;

        var apiValue = ToApiValue(value);

        if (modelName.StartsWith("gpt-4") || modelName.StartsWith("gpt-3.5"))
            throw Unsupported($"Model '{modelName}' does not support reasoning effort, but '{apiValue}' was requested.");

        var supported = DocumentedEfforts.FirstOrDefault(d => IsModel(modelName, d.Key)).Value;
        if (supported != null && !supported.Contains(value))
            throw Unsupported($"Model '{modelName}' does not support reasoning effort '{apiValue}'. Supported values: {string.Join(", ", supported.Select(ToApiValue))}.");

        if (value == GptReasoningEffort.None && ModelsRejectingNone.Any(m => IsModel(modelName, m)))
            throw Unsupported($"Model '{modelName}' does not support reasoning effort '{apiValue}'.");
    }

    public static string ToApiValue(GptReasoningEffort effort) => effort switch
    {
        GptReasoningEffort.None   => "none",
        GptReasoningEffort.Low    => "low",
        GptReasoningEffort.Medium => "medium",
        GptReasoningEffort.High   => "high",
        GptReasoningEffort.XHigh  => "xhigh",
        GptReasoningEffort.Max    => "max",
        _ => throw new ArgumentOutOfRangeException(nameof(effort), effort, "Unknown reasoning effort.")
    };

    // dated variants (e.g. "<model>-2026-01-01") follow their base model
    private static bool IsModel(string modelName, string baseModel) => modelName == baseModel || modelName.StartsWith(baseModel + "-");

    private static ArgumentException Unsupported(string message) => new(message, "options");
}
