using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class MenuCadastrarNotaBanda : Menu
{
   public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        base.Apresentar(bandas);
        ExibirTitulo("Cadastrar nota para uma banda");

        Console.WriteLine("Selecione a banda cadastrada: ");

        ListarBandas(bandas);

        Console.WriteLine("Selecione a banda que deseja cadastrar nota digitando o seu número.");

        int i = int.Parse(Console.ReadLine()!)-1;

        if(i >= 0)
        {
            var elemento = bandas.ElementAt(i);

            if (string.IsNullOrEmpty(elemento.Key))
            {
                Console.WriteLine("A banda selecionada não está cadastrada.");
            }
            else
            {
                Console.Write($"Digite a nota da banda {elemento.Key}: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                elemento.Value.AdicionarNota(nota);

                Console.WriteLine($"A nota {nota.Nota} foi cadastrada para a banda {elemento.Key}");
                Thread.Sleep(2000);

            }
        }
    }
}