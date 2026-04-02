using MauiAppTempoAgora.Services;
using MauiAppTempoAgora.Models;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Connectivity.Current.NetworkAccess == NetworkAccess.None)
                {
                    await DisplayAlertAsync("Sem internet",
                        "Verifique sua conexão com a internet e tente novamente.",
                        "OK");
                    return;
                }
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {

                        string dados_previsao = DataService.TraduzirDescricao(t.description); // tradução do inglês para o português

                        dados_previsao =
                            $"📍 Latitude: {t.lat}\n" +
                            $"📍 Longitude: {t.lon}\n\n" +
                            $"🌤 Clima: ({dados_previsao})\n" +
                            $"🌡 Temp Máx: {t.temp_max}°C\n" +
                            $"🌡 Temp Mín: {t.temp_min}°C\n\n" +
                            $"💨 Vento: {t.speed} m/s\n" +
                            $"👁 Visibilidade: {t.visibility} m\n\n" +
                            $"🌅 Nascer do Sol: {t.sunrise}\n" +
                            $"🌇 Pôr do Sol: {t.sunset}";

                        lbl_res.Text = dados_previsao;

                    }
                    else
                    {
                        lbl_res.Text = "Sem dados de previsão.";
                    }

                }
                else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Cidade não encontrada")) 
                {
                    lbl_res.Text = "❌ Cidade não encontrada. Verifique o nome e tente novamente."; // mensagem de erro caso digite cidade inexistente ou de forma errada
                }
                else
                {
                    lbl_res.Text = "⚠️ Erro ao buscar dados.";
                }
            }
        }
    }
}