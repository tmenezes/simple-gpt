using OpenAI;

namespace SimpleGPT.Core.Clients;

public class GptClientAdapter : IGptClient
{
    private readonly ChatGptClient _chatGptClient;

    internal string ModelName => _chatGptClient.ModelName;

    public GptClientAdapter(string apiKey) : this(Shared.ModelNames.DefaultModel, apiKey) { }
    public GptClientAdapter(string modelName, string apiKey)
    {
        _chatGptClient = new ChatGptClient(modelName, apiKey);
    }
    internal GptClientAdapter(string modelName, string apiKey, OpenAIClientOptions clientOptions)
    {
        _chatGptClient = new ChatGptClient(modelName, apiKey, clientOptions);
    }

    public Task<string> CallGpt(string userInput) => CallGpt(userInput, Shared.GptOptions.DefaultGeneralPurposes);
    public Task<string> CallGpt(string userInput, GptCallOptions options)
    {
        // validate first, so a rejected call does not leave its message in the conversation
        ReasoningEffortSupport.Validate(ModelName, options.ReasoningEffort);

        _chatGptClient.AddChatMessage(ChatMessageType.User, userInput);
        return _chatGptClient.CallGpt(options);
    }
}