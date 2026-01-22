using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class MenuExibirDetalhes : Menu
{
    public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        base.Apresentar(bandas);
        ExibirTitulo("Exibir detalhes da banda");

        ListarBandas(bandas);
        Console.Write("Selecione o número da banda para ver os detalhes: ");

        int i = int.Parse(Console.ReadLine()!)-1;

        if(i >= 0)
        {
            var banda = bandas.ElementAt(i);

            if (string.IsNullOrEmpty(banda.Key))
            {
                Console.WriteLine("A banda selecionada não está cadastrada.");
            }
            else
            {
                Console.WriteLine($"\nDiscografia da banda {banda.Key} (nota {banda.Value.Media}):\n");
                int j = 1;
                foreach (Album album in banda.Value.RetornaAlbums())
                {
                    Console.WriteLine($"{j}. Álbum '{album.Nome}' (nota {album.Media})");
                }
               
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu principal.");
                Console.ReadKey();
            }
        }
    }
}