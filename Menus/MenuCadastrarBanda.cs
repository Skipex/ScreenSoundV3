namespace ScreenSound.Menus;

using ScreenSound.Modelos;
internal class MenuCadastrarBanda : Menu
{
    public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        base.Apresentar(bandas);
        ExibirTitulo("Cadastrar banda");

        Console.Write("Digite o nome da banda que deseja cadastrar: ");
        string nomeBanda = Console.ReadLine()!;

        Banda banda = new Banda(nomeBanda);
        bandas.Add(nomeBanda, banda);

        Console.WriteLine($"A banda {nomeBanda} foi cadastrada com sucesso!");
        Thread.Sleep(2000);
    }
}