using SimpleGPT.Core.Clients;

namespace SimpleGPT.Core;

public static class Shared
{
    internal const string OpenAiBaseUrl = "https://api.openai.com";

    public static class ModelNames
    {
        internal const string DefaultModel = Gpt6Luna;

        // 6.3 series
        public const string Gpt6_3Astra = "gpt-6.3-astra";

        // 6.2 series
        public const string Gpt6_2Astra = "gpt-6.2-astra";
        public const string Gpt6_2Sol   = "gpt-6.2-sol";

        // 6.1 series
        public const string Gpt6_1Sol   = "gpt-6.1-sol";
        public const string Gpt6_1Terra = "gpt-6.1-terra";

        // 6 series
        public const string Gpt6Astra = "gpt-6-astra";
        public const string Gpt6Sol   = "gpt-6-sol";
        public const string Gpt6Luna  = "gpt-6-luna";

        // 5.6 series
        public const string Gpt5_6Sol   = "gpt-5.6-sol";
        public const string Gpt5_6Terra = "gpt-5.6-terra";
        public const string Gpt5_6Luna  = "gpt-5.6-luna";

        // other 5.x series
        public const string Gpt5_5      = "gpt-5.5";
        public const string Gpt5_5Pro   = "gpt-5.5-pro";
        public const string Gpt5_4      = "gpt-5.4";
        public const string Gpt5_4Mini  = "gpt-5.4-mini";
        /// <summary>Deprecated: OpenAI shuts it down on Apr 1, 2027.</summary>
        public const string Gpt5_4Nano  = "gpt-5.4-nano";
        public const string Gpt5_4Pro   = "gpt-5.4-pro";
        public const string Gpt5_2      = "gpt-5.2";
        public const string Gpt5_2Pro   = "gpt-5.2-pro";

        // 4.x series (and older)
        /// <summary>Deprecated: OpenAI shuts it down on Jan 14, 2027.</summary>
        public const string Gpt4_1 = "gpt-4.1"; 
        [Obsolete("Shut down by OpenAI on Oct 23, 2026.")]
        public const string Gpt4 = "gpt-4";
        [Obsolete("Shut down by OpenAI on Mar 26, 2026.")]
        public const string Gpt4Turbo = "gpt-4-0125-preview";
        [Obsolete("Shut down by OpenAI on Oct 23, 2026.")]
        public const string Gpt3Turbo = "gpt-3.5-turbo";
        [Obsolete("Shut down by OpenAI on Oct 23, 2026.")]
        public const string Gpt3Turbo0125 = "gpt-3.5-turbo-0125";
        [Obsolete("Shut down by OpenAI on Sep 28, 2026.")]
        public const string Gpt3Turbo1106 = "gpt-3.5-turbo-1106";
        [Obsolete("Shut down by OpenAI on Sep 28, 2026.")]
        public const string Gpt3TurboInstruct = "gpt-3.5-turbo-instruct";
    }

    public static class GptOptions
    {
        public static GptCallOptions DefaultGeneralPurposes => new();
        public static GptCallOptions DefaultForEvaluator => new()
        {
            Temperature = 0.9f,
            MaxTokens = 256,
            PresencePenalty = 0.5f,
            Top = 1
        };

        // gpt-6-luna rejects these sampling values (HTTP 400, unsupported_value), and a small token cap can be used up by reasoning
        internal static GptCallOptions EvaluatorDefaultsFor(IGptClient client) =>
            client is GptClientAdapter adapter && (adapter.ModelName.StartsWith("gpt-6-") || adapter.ModelName.StartsWith("gpt-6."))
                ? new()
                : DefaultForEvaluator;
    }
}