namespace SimpleGPT.Core.Clients;

/// <summary>How much reasoning a model does before it answers. Supported values depend on the model.</summary>
public enum GptReasoningEffort
{
    None,
    Low,
    Medium,
    High,
    XHigh,
    Max
}
