using SmartMoney.Models;
using SmartMoney.Services;
namespace SmartMoney.Pages;

public partial class AddTransactionPage : ContentPage
{
    ApiService _api = new ApiService();
    public AddTransactionPage()
    {
        InitializeComponent();
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (!decimal.TryParse(txtMonto.Text, out decimal monto))
        {
            await DisplayAlert("Error", "Monto inválido", "OK");
            return;
        }

        var tx = new Transaction
        {
            Categoria = txtCategoria.Text,
            Nota = txtNota.Text,
            Monto = monto,
            EsGasto = swGasto.IsToggled,
            Fecha = DateTime.Now
        };

        var nuevaTx = await _api.CreateTransactionAsync(tx);
        if (nuevaTx != null)
        {
            await DisplayAlert("Éxito", "Transacción guardada", "OK");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo guardar", "OK");
        }

    }
}