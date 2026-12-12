using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Infrastructure.Configurations;
using OpenAI.Chat;

namespace OmniAgent.Knowledge.Infrastructure.AI;

public sealed class ClaudeChatCompletionService : IChatCompletionService
{
    private readonly AzureOpenAIClient _client;
    private readonly FoundryOptions _options;
    public ClaudeChatCompletionService(
        IOptions<FoundryOptions> options)
    {
        _options = options.Value;

        _client =
            new AzureOpenAIClient(
                new Uri(_options.Endpoint),
                new AzureKeyCredential(
                    _options.ApiKey));
    }

    public async Task<string>
        GenerateAsync(
            string prompt,
            CancellationToken ct)
    {
        //var response =
        //await _client
        //    .GetChatClient(
        //        _options.ChatDeployment,
        //        new ChatCompletionsOptions
        //        {
        //            Messages =
        //            {
        //                new ChatRequestUserMessage(
        //                    prompt)
        //            },

        //            Temperature = 0.1f,

        //            MaxTokens = 1200
        //        },
        //        ct);
        var chatClient = _client.GetChatClient(_options.ChatDeployment);
        var messages = new List<ChatMessage> { new UserChatMessage(prompt) };

        var response = await chatClient.CompleteChatAsync(
            messages,
            new ChatCompletionOptions
            {
                Temperature = 0.7f,
                FrequencyPenalty = 0f,
                PresencePenalty = 0f
            }
        );
        return response.Value.Content.Last().Text;
    }
}