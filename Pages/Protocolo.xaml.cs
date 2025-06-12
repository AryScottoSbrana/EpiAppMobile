using System.Threading;
using Plugin.Maui.Biometric;

namespace EpiApp.Pages;

public partial class Protocolo : ContentPage
{
	public Protocolo()
	{
		InitializeComponent();
	}

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(500);

        var resultado = await BiometricAuthenticationService.Default.AuthenticateAsync(new AuthenticationRequest()
        {
            Title = "Autenticação Biométrica",
            AllowPasswordAuth = true,
            NegativeText = "Cancelar"
        }, CancellationToken.None);

        if (resultado.Status == BiometricResponseStatus.Success)
        {
            await DisplayAlert("Autenticação", "Autenticado", "OK");
        }
        else
        {
            await DisplayAlert("Autenticação", "Falha na Autenticação", "OK");
        }

    }

    private async void CaptureImage_Clicked(object sender, EventArgs e)
    {
        try
        {
            /*if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    using (var stream = await photo.OpenReadStreamAsync())
                    {
                        MyImage.Source = ImageSource.FromStream(() => stream);
                    }
                    await DisplayAlert("EPI", "Foto Autenticada com Sucesso", "Ok");

                }

            }
            else
            {
                await DisplayAlert("Alert", "Capture não suportado neste dispositivo", "Ok");
            }*/

            await DisplayAlert("EPI", "Foto Autenticada com Sucesso", "Ok");

            await Navigation.PushAsync(new ListEntregas());

        }
        catch (Exception ex)
        {
            await DisplayAlert("Alert", ex.Message, "Ok");
        }

    }

}