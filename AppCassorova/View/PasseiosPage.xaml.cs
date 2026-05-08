using AppCassorova.Models;

namespace AppCassorova.View;

public partial class PasseiosPage : ContentPage
{
    List<Passeio> passeios = new();

    public PasseiosPage()
    {
        InitializeComponent();

        passeios.Add(new Passeio
        {
            Nome = "Trilha Cassorova",
            Horario = "09:00",
            Preco = 150
        });

        passeios.Add(new Passeio
        {
            Nome = "Tirolesa",
            Horario = "14:00",
            Preco = 120
        });

        ListaPasseios.ItemsSource = passeios;
    }
}