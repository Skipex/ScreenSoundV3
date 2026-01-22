using ScreenSound.Menus;
using ScreenSound.Modelos;
using OpenAI;

// var client = new OpenAIClient("");




// var response = await client.Responses.CreateAsync(new ResponseCreateRequest
//         {
//             Model = "gpt-5",
//             Input = "Say 'this is a test.'"
//         });

//         Console.WriteLine($"[ASSISTANT]: {response.OutputText()}");

// static async Task Main()
//     {
//         var client = new OpenAIClient(
//             Environment.GetEnvironmentVariable("OPENAI_API_KEY")
//         );

//         var response = await client.GetChatClient().crea  //.Responses.CreateAsync(new ResponseCreateRequest
//         {
//             Model = "gpt-5",
//             Input = "Say 'this is a test.'"
//         });

//         Console.WriteLine($"[ASSISTANT]: {response.OutputText()}");
//     }


// 

// Screen Sound
Banda pitty = new("Pitty");
pitty.AdicionarNota(new Avaliacao(10));
pitty.AdicionarNota(new Avaliacao(8));
pitty.AdicionarNota(new Avaliacao(6));

Banda ira = new("Ira!");
ira.AdicionarNota(new Avaliacao(9));
ira.AdicionarNota(new Avaliacao(8));

Banda skank = new("Skank");

Dictionary<string, Banda> cadastroBandas = new();

cadastroBandas.Add(pitty.Nome, pitty);
cadastroBandas.Add(ira.Nome, ira);
cadastroBandas.Add(skank.Nome, skank);

Dictionary<int, Menu> opcoes = new();
opcoes.Add(1, new MenuCadastrarBanda());
opcoes.Add(2, new MenuRegistrarAlbum());
opcoes.Add(3, new MenuExibirBandas());
opcoes.Add(4, new MenuCadastrarNotaBanda());
opcoes.Add(5, new MenuCadastrarNotaAlbum());
opcoes.Add(6, new MenuExibirDetalhes());
opcoes.Add(0, new MenuSair());




void Principal()
{
    Console.Clear();
    Menu.ExibirLogo();
    Menu.ExibirOpcoes();

    int opcaoEscolhida = int.Parse(Console.ReadLine()!);

    if (opcoes.ContainsKey(opcaoEscolhida))
    {
        Menu menuASerExibido = opcoes[opcaoEscolhida];
        menuASerExibido.Apresentar(cadastroBandas);
        if (opcaoEscolhida > 0) Principal();
    }
    else
    {
        Console.WriteLine("Opção inválida.");
        Thread.Sleep(2000);
        Principal();
    }
}

Principal();

/*
const string apiKey = ""; 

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

*/