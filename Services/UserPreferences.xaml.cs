namespace EpiApp.Services;

public partial class UserPreferences : ContentPage
{
	public UserPreferences()
	{
		InitializeComponent();

        IEnumerator<string> enumerator = GlobalEnumerator.Instance.GetEnumerator();

        enumerator.MoveNext();
        this.txtVersao.Text = enumerator.Current;

        enumerator.MoveNext();
        this.txtVersaoData.Text = enumerator.Current;

    }

    public void OnSaveButton(object sender, EventArgs e)
    {
        //NavigationPage nova = new NavigationPage(new ListMateriais());

        Navigation.PushAsync(new ListMateriais());
    }

    public void OnCheckPassword(object sender, EventArgs e)
    {

        bool wSenha = false;
        if (chkSenha.IsChecked == true)
        {
            wSenha = true;
        }

        Senhas.IsVisible = wSenha;

    }

    public void OnEsqueciSenha(object sender, EventArgs e)
    {
        DisplayAlert("EPI", "A nova senha foi enviada para o seu e-mail!", "OK");
    }

}