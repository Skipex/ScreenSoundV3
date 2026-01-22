namespace ScreenSound.Menus;

using ScreenSound.Modelos;
internal class MenuCadastrarNotaAlbum : Menu
{
    public override void Apresentar(Dictionary<string, Banda> cadastroBandas)
    {
        base.Apresentar(cadastroBandas);
        ExibirTitulo("Cadastrar nota para um álbum");

        ListarBandas(cadastroBandas);

        Console.Write("Selecione o número da banda para ver os ábuns cadastrados: ");

        int i = int.Parse(Console.ReadLine()!)-1;

        if(i >= 0)
        {
            var bandaSelecionada = cadastroBandas.ElementAt(i);

            if (string.IsNullOrEmpty(bandaSelecionada.Key))
            {
                Console.WriteLine("A banda selecionada não está cadastrada.");
            } 
            else
            {
                Banda banda = cadastroBandas[bandaSelecionada.Key];
                if(banda.RetornaQuantidadeDeAlbums() == 0)
                {
                    Console.WriteLine("\nA banda selecionada não possui álbuns cadastrados.");
                }
                else
                {
                    Console.WriteLine($"\nÁlbuns cadastrados para a banda {bandaSelecionada.Key}:\n");
                    var albumsDaBanda = banda.RetornaAlbums();

                    for (int j = 0; j < albumsDaBanda.Count; j++)
                    {
                        Console.WriteLine($"{j + 1}. {albumsDaBanda[j].Nome}");
                    }
                    Console.Write($"\nSelecione o álbum da banda {bandaSelecionada.Key}: ");

                    int indiceAlbum = int.Parse(Console.ReadLine()!) - 1;

                    if (indiceAlbum >= 0 && indiceAlbum < albumsDaBanda.Count)
                    {
                        var albumSelecionado = albumsDaBanda[indiceAlbum];

                        Console.Write($"\nDigite a nota para o álbum {albumSelecionado.Nome}: ");
                        Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                        albumSelecionado.AdicionarNota(nota);

                        Console.WriteLine($"\nA nota {nota.Nota} foi cadastrada para o álbum {albumSelecionado.Nome}");
                    }
                    else
                    {
                        Console.WriteLine("Álbum inválido.");
                    }
                }
            }
        }
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}