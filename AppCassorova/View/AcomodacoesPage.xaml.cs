using AppCassorova.Models;

namespace AppCassorova.View;

public partial class AcomodacoesPage : ContentPage
{
    List<Quarto> quartos = new();

    public AcomodacoesPage()
    {
        InitializeComponent();

        quartos.Add(new Quarto
        {
            Nome = "Suíte Master",
            Descricao = "Vista para cachoeira",
            Preco = 850
        });

        quartos.Add(new Quarto
        {
            Nome = "Chalé Premium",
            Descricao = "Piscina privativa",
            Preco = 1200
        });

        ListaQuartos.ItemsSource = quartos;
    }
}