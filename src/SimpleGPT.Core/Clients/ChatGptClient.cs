using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace SimpleGPT.Core.Clients;

public class ChatGptClient : IChatGptClient
{
    private readonly OpenAIClient      _client;
    private readonly ChatClient        _chatClient;
    private readonly List<ChatMessage> _messages = new();

    internal string ModelName { get; }

    public string Conversation => _messages.Select(m => m.ToString()).Aggregate((a, b) => $"{a}\n{b}") ?? "";

    // ctor
    public ChatGptClient(string apiKey) : this(Shared.ModelNames.DefaultModel, apiKey) { }
    public ChatGptClient(string modeName, string apiKey) : this(modeName, apiKey, new OpenAIClientOptions()) { }
    internal ChatGptClient(string modeName, string apiKey, OpenAIClientOptions clientOptions)
    {
        ModelName = modeName;
        _client = new OpenAIClient(new ApiKeyCredential(apiKey), clientOptions);
        _chatClient = _client.GetChatClient(modeName);
    }

    // public
    public void AddChatMessage(ChatMessageType type, string message)
    {
        var chatMessage = CreateChatMessage(type.ToString(), message);
        _messages.Add(chatMessage);
    }

    public Task<string> CallGpt() => CallGpt(Shared.GptOptions.DefaultGeneralPurposes);
    public async Task<string> CallGpt(GptCallOptions options)
    {
        ReasoningEffortSupport.Validate(ModelName, options.ReasoningEffort);

        var chatCompletionsOptions = new ChatCompletionOptions
        {
            Temperature = options.Temperature,
            MaxOutputTokenCount = options.MaxTokens,
            PresencePenalty = options.PresencePenalty
        };

        if (options.ReasoningEffort is { } effort)
        {
#pragma warning disable OPENAI001 // the SDK marks reasoning effort as experimental
            chatCompletionsOptions.ReasoningEffortLevel = new ChatReasoningEffortLevel(ReasoningEffortSupport.ToApiValue(effort));
#pragma warning restore OPENAI001
        }

        var response = await _chatClient.CompleteChatAsync(_messages, chatCompletionsOptions);
        var responseContent = response.Value.Content.First().Text;

        var chatMessage = CreateChatMessage(response.Value.Role.ToString(), responseContent);
        _messages.Add(chatMessage);

        return responseContent;
    }

    // private
    private ChatMessage CreateChatMessage(string chatMessageType, string message)
    {
        ChatMessage chatMessage = chatMessageType.ToLowerInvariant() switch
        {
            "system" => new SystemChatMessage(message),
            "assistant" => new AssistantChatMessage(message),
            "user" => new UserChatMessage(message),
            _ => throw new ArgumentOutOfRangeException(nameof(chatMessageType))
        };
        return chatMessage;
    }
}