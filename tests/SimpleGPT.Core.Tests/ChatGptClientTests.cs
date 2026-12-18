using FluentAssertions;
using Newtonsoft.Json.Linq;
using SimpleGPT.Core.Clients;

namespace SimpleGPT.Core.Tests;

public class ChatGptClientTests
{
    private readonly StubChatTransport _transport = new();

    [Fact]
    public async Task WhenReasoningEffortIsUnset_ShouldNotSendIt()
    {
        var result = await CreateAdapter("gpt-6-luna").CallGpt("hi");

        result.Should().Be("answer");
        _transport.Requests.Single().ContainsKey("reasoning_effort").Should().BeFalse();
    }

    [Theory]
    [InlineData(GptReasoningEffort.None,   "none")]
    [InlineData(GptReasoningEffort.Low,    "low")]
    [InlineData(GptReasoningEffort.Medium, "medium")]
    [InlineData(GptReasoningEffort.High,   "high")]
    [InlineData(GptReasoningEffort.XHigh,  "xhigh")]
    [InlineData(GptReasoningEffort.Max,    "max")]
    public async Task WhenReasoningEffortIsSet_ShouldSendIt(GptReasoningEffort effort, string expected)
    {
        await CreateAdapter("gpt-6-luna").CallGpt("hi", WithEffort(effort));

        SentEffort().Should().Be(expected);
    }

    [Theory]
    [InlineData("gpt-6.3-astra",          GptReasoningEffort.None)]
    [InlineData("gpt-6.2-sol",            GptReasoningEffort.None)]
    [InlineData("gpt-6.2-astra",          GptReasoningEffort.None)]
    [InlineData("gpt-6.1-sol",            GptReasoningEffort.None)]
    [InlineData("gpt-6.1-sol-2026-01-01", GptReasoningEffort.None)]
    [InlineData("gpt-6-astra",            GptReasoningEffort.None)]
    [InlineData("gpt-4.1",                GptReasoningEffort.Low)]
    [InlineData("gpt-3.5-turbo",          GptReasoningEffort.Low)]
    public async Task WhenCombinationIsUnsupported_ShouldFailWithoutSendingOrKeepingTheMessage(string model, GptReasoningEffort effort)
    {
        var client = CreateAdapter(model);

        var act = () => client.CallGpt("rejected", WithEffort(effort));

        await act.Should().ThrowAsync<ArgumentException>().WithMessage($"*'{model}'*'{effort.ToString().ToLowerInvariant()}'*");
        _transport.Requests.Should().BeEmpty();

        await client.CallGpt("accepted");
        _transport.Requests.Single()["messages"]!.Should().ContainSingle();
    }

    [Fact]
    public async Task WhenChatClientGetsUnsupportedCombination_ShouldListSupportedValues()
    {
        var client = new ChatGptClient("gpt-6.1-sol", "test-key", _transport.ClientOptions);
        client.AddChatMessage(ChatMessageType.User, "hi");

        var act = () => client.CallGpt(WithEffort(GptReasoningEffort.None));

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*low, medium, high, xhigh, max*");
        _transport.Requests.Should().BeEmpty();
    }

    [Theory]
    [InlineData("gpt-6.2-sol", GptReasoningEffort.Max,  "max")]
    [InlineData("gpt-7-nova",  GptReasoningEffort.None, "none")]
    public async Task WhenSupportIsNotDocumented_ShouldLetTheApiDecide(string model, GptReasoningEffort effort, string expected)
    {
        await CreateAdapter(model).CallGpt("hi", WithEffort(effort));

        SentEffort().Should().Be(expected);
    }

    [Fact]
    public void WhenModelIsNotGiven_ShouldUseGpt6Luna()
    {
        new ChatGptClient("test-key").ModelName.Should().Be("gpt-6-luna");
        new GptClientAdapter("test-key").ModelName.Should().Be("gpt-6-luna");
        new GptClientFactory().Create("test-key").Should().BeOfType<GptClientAdapter>().Which.ModelName.Should().Be("gpt-6-luna");
    }

    private GptClientAdapter CreateAdapter(string model) => new(model, "test-key", _transport.ClientOptions);
    private static GptCallOptions WithEffort(GptReasoningEffort effort) => new() { ReasoningEffort = effort };
    private string? SentEffort() => _transport.Requests.Single()["reasoning_effort"]!.Value<string>();
}
