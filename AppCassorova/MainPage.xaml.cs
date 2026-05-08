using AppCassorova.View;
using Microsoft.Maui.Controls;

namespace AppCassorova;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void IrAcomodacoes(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AcomodacoesPage());
    }

    private async void IrPasseios(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PasseiosPage());
    }

    private async void IrPagamentos(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PagamentoPage());
    }

    private async void IrReservas(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReservaPage());
    }

    private async void IrAvaliacoes(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AvaliacoesPage());
    }
}