using System.ClientModel.Primitives;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using OpenAI;

namespace SimpleGPT.Core.Tests;

/// <summary>Records chat requests and returns a fixed completion, so tests never call the API.</summary>
internal sealed class StubChatTransport : HttpMessageHandler
{
    private const string Response = "{\"id\":\"1\",\"object\":\"chat.completion\",\"created\":1,\"model\":\"m\",\"choices\":[{\"index\":0,\"finish_reason\":\"stop\",\"message\":{\"role\":\"assistant\",\"content\":\"answer\"}}]}";

    public List<JObject> Requests { get; } = new();

    public OpenAIClientOptions ClientOptions => new() { Transport = new HttpClientPipelineTransport(new HttpClient(this)) };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(JObject.Parse(await request.Content!.ReadAsStringAsync(cancellationToken)));
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Response, Encoding.UTF8, "application/json") };
    }
}
