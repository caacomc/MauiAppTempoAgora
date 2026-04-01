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
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {

                        string dados_previsao = "";

                        dados_previsao =
                                     $"📍 Latitude: {t.lat}\n" +
                                     $"📍 Longitude: {t.lon}\n\n" +
                                     $"🌤 Clima: {t.main} ({t.description})\n" +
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
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
        }
    }
}
