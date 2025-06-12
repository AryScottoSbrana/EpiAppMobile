using System.Collections.ObjectModel;
using EpiApp.Models;

namespace EpiApp.Pages;

public partial class Entrega : ContentPage
{

    public ObservableCollection<Destinatario> destinatario { get; set; }
    public ObservableCollection<Material> material { get; set; }

    public string Nome { get; set; }
    public string Depto { get; set; }
    public string Fone { get; set; }
    public string Imagem { get; set; }


    public Entrega()
    {
        InitializeComponent();

        Nome = "Deodoro da Fonseca";
        Depto = "Mecânico";
        Fone = "Fone: 1111";
        Imagem = "deodoro.webp";

        /*destinatario =
            [
                new Destinatario { Nome = "Deodoro da Fonseca", Depto = "Mecânico", Fone = "Fone: 1111", Imagem = "deodoro.webp" }
            ];*/

        Load_Items();

        BindingContext = this;

    }

    public void Load_Items()
    {

        material =
            [
                new Material { Ds_Material = "Bota", Ds_Especificacao = "Bota de Cano Extra Longo Tipo E", Qt_Entrega = "3", Nm_Imagem="bota.webp"},
                new Material { Ds_Material = "Braçadeira", Ds_Especificacao = "Braçadeira", Qt_Entrega = "1", Nm_Imagem="bracadeira.webp"},
                new Material { Ds_Material = "Calça", Ds_Especificacao = "Calça", Qt_Entrega = "4", Nm_Imagem="calca.webp"},
                new Material { Ds_Material = "Protetor Auditivo", Ds_Especificacao = "Protetor Auditivo", Qt_Entrega = "8", Nm_Imagem = "auditivo.webp" },
                new Material { Ds_Material = "Capacete", Ds_Especificacao = "Capacete", Qt_Entrega = "1", Nm_Imagem="capacete.webp"}
            ];

    }

    public void Entregar(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Protocolo());
    }

}