namespace ScreenSound.Menus;

using ScreenSound.Modelos;
internal class MenuRegistrarAlbum : Menu
{
    public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        base.Apresentar(bandas);
        ExibirTitulo("Registrar álbum para uma banda");

        Console.WriteLine("Selecione a banda cadastrada: ");

        ListarBandas(bandas);

        Console.WriteLine("Selecione a banda que deseja registrar um álbum digitando o seu número.");

        int i = int.Parse(Console.ReadLine()!) - 1;

        if (i >= 0)
        {
            var elemento = bandas.ElementAt(i);

            if (string.IsNullOrEmpty(elemento.Key))
            {
                Console.WriteLine("A banda selecionada não está cadastrada.");
            }
            else
            {
                Console.Write($"Digite o nome do álbum da banda {elemento.Key}: ");
                string nomeAlbum = Console.ReadLine()!;
                Album album = new(nomeAlbum);
                elemento.Value.AdicionarAlbum(album);

                Console.WriteLine($"O álbum {album.Nome} foi registrado para a banda {elemento.Key}");
                Console.WriteLine($"Foram cadastradas {Album.RetornarQuantidadeDeAlbums()} álbuns no sistema.");
                Thread.Sleep(2000);

            }
        }
    }
}