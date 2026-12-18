# SimpleGPT.Core
Simplistic library for adding ChatGPT in your application for problem solving and context evaluation/recommendation. Uses OpenAI's GPT APIs

## Basic Clients
There are two basic clients for the Chat and Completions OpenAI APIs respectively

The **ChatGptClient** and the **GptCompletionsClient**
```csharp
using SimpleGPT.Core;
using SimpleGPT.Core.Clients;

const string GPT_API_KEY = "< api-key-here >";
var chatGpt = new ChatGptClient(Shared.ModelNames.Gpt6Luna, GPT_API_KEY);

chatGpt.AddChatMessage(ChatMessageType.System, "You're a system that help users to get their answers/ideas");
chatGpt.AddChatMessage(ChatMessageType.User, "Give me ideas for a new software");

var result = await chatGpt.CallGpt();
```

When no model is given, `ChatGptClient` and `GptClientFactory` use `gpt-6-luna`.

### Reasoning effort
Set `ReasoningEffort` to choose how much a model reasons before answering. When it is not set, nothing is sent and the model uses its own default.
```csharp
var result = await chatGpt.CallGpt(new GptCallOptions { ReasoningEffort = GptReasoningEffort.High });
```

| Model | Supported values |
|---|---|
| `gpt-6.1-terra`, `gpt-6-sol`, `gpt-6-luna` | `None`, `Low`, `Medium`, `High`, `XHigh`, `Max` |
| `gpt-6.3-astra`, `gpt-6.1-sol`, `gpt-6-astra` | `Low`, `Medium`, `High`, `XHigh`, `Max` |
| `gpt-6.2-sol`, `gpt-6.2-astra` | `None` is rejected; other values are validated by the API |
| GPT-4 and GPT-3.5 models | Not supported |

Combinations known to be unsupported throw an `ArgumentException` before any request is sent. For other models, the API validates the value.

Reasoning counts towards `MaxTokens`, so a low limit can leave no room for the answer. `GptCompletionsClient` ignores this option.


## Evaluator Client
This client has a built-in "framework" of a problem solving using ChatGPT APIs. It helps you to specify the problem, the state/context and then make questions on top of that.
```csharp
using SimpleGPT.Core;

const string GPT_API_KEY = "<api-key-here>";
var gptClient = new GptClientFactory().Create(GPT_API_KEY);

var knowledgeBase = "<the specific knowledge base for your problem>";
var context = "<current context or state of the scenario you want to make question onto>";
var question = "<the question based on konwledge/context>";

var evaluator = new GptEvaluator(gptClient, knowledgeBase, context);
var result = await evaluator.Evaluate(question);
```

## Decisions API

`GptDecisionMaker` evaluates text using OpenAI's [Decisions API](https://developers.openai.com/api/docs/guides/decisions). It uses the `gpt-6-luna` model and sends requests directly to `/v1/decisions`: the official OpenAI .NET client 2.14.0 does not expose a Decisions client. The library remains compatible with .NET 6. Image inputs are not supported.

Supply a reusable `HttpClient`, an API key from a secure source, shared knowledge and context, and a named question. The caller owns the `HttpClient`. An optional constructor overload accepts custom preset instructions before the knowledge and context arguments. Each `Evaluate` call sends one question.

```csharp
using SimpleGPT.Core;

var apiKey = "<api-key-here>";
using var httpClient = new HttpClient();
var maker = new GptDecisionMaker(httpClient, apiKey,
    "Returns are handled by billing; delivery issues are handled by shipping.",
    "The customer says their order arrived damaged."
);

var choice = await maker.Evaluate(new ChoiceQuestion("department", "Which department should handle this?", new[]
{
    new DecisionChoice("billing", "Returns and refunds"),
    new DecisionChoice("shipping", "Delivery issues")
}));

if (!choice.IsRefused)
{
    Console.WriteLine($"Department: {choice.Answer!.Choice.Value}; confidence: {choice.Answer.Confidence}");
}
```

---
Note that:
- Predicate answers provide a probability from 0 to 1. 
- Choice answers provide the selected string or Boolean value, confidence, and a probability for each choice. 
- Score answers provide confidence and per-level probabilities; the score is the probability-weighted average of the zero-based level indices and can fall between levels. 

Use application-specific thresholds when interpreting results. 
A refusal has no answer and is available through `Refusal`.

## Sample
![Sample](res/simple-gpt-sample.jpg)