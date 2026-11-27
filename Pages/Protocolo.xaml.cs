using Microsoft.Maui.Media;
using Plugin.Maui.Biometric;
using System.IO;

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

    private async void OnTirarFotoClicked(object sender, EventArgs e)
    {
        try
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var foto = await MediaPicker.Default.CapturePhotoAsync();

                if (foto != null)
                {
                    var stream = await foto.OpenReadAsync();
                    this.FotoCapturada.Source = ImageSource.FromStream(() => stream);

                    using var content = new MultipartFormDataContent();
                    content.Add(new StreamContent(stream), "arquivo", "foto.jpg");

                    var httpClient = new HttpClient();
                    var response = await httpClient.PostAsync("https://www.synthesis.com.br/user/upload", content);

                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Sucesso", "Foto enviada com sucesso!", "OK");
                    }
                    else
                    {
                        await DisplayAlert("Erro", $"Falha ao enviar: {response.StatusCode}", "OK");
                    }
                }

                await Navigation.PopToRootAsync(); // volta para a lista da aba Entregas

            }
            else
            {
                await DisplayAlert("Erro", "Captura de foto não suportada neste dispositivo.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Falha ao capturar foto: {ex.Message}", "OK");
        }
    }

}