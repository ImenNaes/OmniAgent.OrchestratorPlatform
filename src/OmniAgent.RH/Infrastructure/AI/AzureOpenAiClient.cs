//using Azure;
//using Azure.AI.OpenAI;
//using Microsoft.Extensions.Options;
//using OpenAI.Chat;

//namespace OmniAgent.RH.Infrastructure.AI
//{
//    public class AzureOpenAiClient : IAzureOpenAiClient
//    {
//        private readonly AzureOpenAIClient _client;
//        private readonly AISettings _options;
//        private readonly ILogger _logger;
//        public AzureOpenAiClient(IOptions<AISettings> options, ILogger<AzureOpenAiClient> logger)
//        {
//            _options = options.Value;
//            _logger = logger;

//            _client = new AzureOpenAIClient(
//                   new Uri(_options.OpenAI.Endpoint!),
//                   new AzureKeyCredential(_options.OpenAI.Key!)
//            );
//        }

//        public async Task<string> CompleteAsync(string prompt, string model, CancellationToken ct = default)
//        {
//            //var deployment = string.IsNullOrWhiteSpace(model) ? _defaultModel : model;

//            //var response = await _client.GetChatCompletionsAsync(
//            //    deployment,
//            //    new ChatCompletionsOptions
//            //    {
//            //        Messages =
//            //        {
//            //        new ChatMessage(ChatRole.System, "Tu es l'assistant RH de la banque. Tu dois respecter les politiques internes."),
//            //        new ChatMessage(ChatRole.User, prompt)
//            //        }
//            //    },
//            //    ct
//            //);

//            try
//            {
//                var chatClient = _client.GetChatClient(_options.OpenAI.DeploymentModelName);
//                var messages = new List<ChatMessage> { new UserChatMessage(prompt) };

//                var response = await chatClient.CompleteChatAsync(
//                    messages,
//                    new ChatCompletionOptions
//                    {
//                        Temperature = 0.7f,
//                        FrequencyPenalty = 0f,
//                        PresencePenalty = 0f
//                    }
//                );

//                var chatResponse = response.Value.Content.Last().Text;
//                _logger.LogInformation("Réponse générée : {Response}", chatResponse);
//                return chatResponse;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Erreur dans GenerateChatAsync");
//                throw;
//            }

//            //  return response.Value.Choices[0].Message.Content;
//        }
//    }
//}
