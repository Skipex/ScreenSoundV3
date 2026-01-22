/*
using System;
using System.Threading.Tasks;
using OpenAI.Interfaces;
using OpenAI.ObjectModels;
using OpenAI.ObjectModels.RequestModels;
using OpenAI.ObjectModels.ResponseModels;
using OpenAI.Managers;
/*
public class OpenAISDKExample
{
    public static async Task Main(string[] args)
    {
        // ⚠️ IMPORTANTE: O SDK pode ler a chave automaticamente de uma variável de ambiente 
        // chamada 'OPENAI_API_KEY'. Para simplificar, colocamos aqui, mas é melhor usar variáveis de ambiente.
        const string apiKey = "SUA_CHAVE_DE_API_AQUI"; 
        
        Console.WriteLine("🤖 Inicializando cliente e enviando prompt...");
        
        // 1. Inicializar o cliente com a chave de API
        // A OpenAIService implementa a interface IOpenAIService
        IOpenAIService openAiService = new OpenAIService(new OpenAI.OpenAiOptions()
        {
            ApiKey = apiKey
        });

        // 2. Criar a requisição
        var completionRequest = new ChatCompletionCreateRequest
        {
            // Definir as mensagens (o prompt)
            Messages = new System.Collections.Generic.List<ChatMessage>
            {
                // Mensagem de Sistema (opcional, define o comportamento do assistente)
                ChatMessage.FromSystem("Você é um assistente prestativo e conciso que responde em português."),
                // Mensagem do Usuário (o prompt real)
                ChatMessage.FromUser("Qual é a principal vantagem de usar o .NET para desenvolvimento web hoje?"),
            },
            // Escolher o modelo (gpt-4o é o mais recente e poderoso)
            Model = Models.Gpt4o,
            // Outras configurações
            MaxTokens = 100, // Limita o tamanho da resposta
            Temperature = 0.7f // Controla a criatividade/aleatoriedade (0.0 a 2.0)
        };

        // 3. Chamar a API
        ChatCompletionCreateResponse result = await openAiService.ChatCompletion.CreateCompletion(completionRequest);

        Console.WriteLine("\n--- Resposta da API via SDK ---");
        
        // 4. Processar a resposta e extrair o texto
        if (result.Successful)
        {
            string? assistantResponse = result.Choices[0].Message.Content;
            Console.WriteLine(assistantResponse);
        }
        else
        {
            // Tratar erros de forma mais limpa com o SDK
            Console.WriteLine($"Erro na chamada da API: {result.Error?.Code} - {result.Error?.Message}");
        }
        
        Console.WriteLine("------------------------------\n");
    }
}*/