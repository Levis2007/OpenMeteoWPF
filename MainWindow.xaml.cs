using OpenMeteoWPF.Model;
using OpenMeteoWPF.Services;
using System.Linq.Expressions;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Net.Http.Headers;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace OpenMeteoWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer oraTimer = new DispatcherTimer();
        DispatcherTimer idojarasTimer = new DispatcherTimer();

        DateTime utolsoFrissites = DateTime.MinValue;
        DateTime utolsoMentettOra = DateTime.MinValue;

        List<string> korabbiAdatok = new List<string>();

        bool betoltve = false;
        bool betoltesFolyamatban = false;

        DispatcherTimer frissito = new DispatcherTimer();
        Hetnapos hetnapos = null;
        String hetnapos_url =
           "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&current=temperature_2m,precipitation&hourly=temperature_2m,precipitation&timezone=auto";
        public MainWindow()
        {
            InitializeComponent();

            DateTime most = DateTime.Now;

            utolsoFrissites = new DateTime(
                most.Year,
                most.Month,
                most.Day,
                most.Hour,
                (most.Minute / 15) * 15,
                0
            );

            _ = LoadOpenMeteo();

            oraTimer.Interval = TimeSpan.FromSeconds(1);
            oraTimer.Tick += oraTimer_Tick;
            oraTimer.Start();

            idojarasTimer.Interval = TimeSpan.FromSeconds(1);
            idojarasTimer.Tick += idojarasTimer_Tick;
            idojarasTimer.Start();
        }

        private void oraTimer_Tick(object sender, EventArgs e)
        {
            DateTime most = DateTime.Now;

            aktualisOra.Content = most.ToString("yyyy.MM.dd HH:mm:ss");

            DateTime aktualisOraKezdete = new DateTime(
                most.Year,
                most.Month,
                most.Day,
                most.Hour,
                0,
                0
            );

            if (utolsoMentettOra != aktualisOraKezdete)
            {
                if (utolsoMentettOra != DateTime.MinValue)
                {
                    ElozoIdojarasMentese();
                }

                utolsoMentettOra = aktualisOraKezdete;
            }
        }

        private async void idojarasTimer_Tick(object sender, EventArgs e)
        {
            DateTime most = DateTime.Now;

            DateTime aktualisNegyedor = new DateTime(
                most.Year,
                most.Month,
                most.Day,
                most.Hour,
                (most.Minute / 15) * 15,
                0
            );

            if (aktualisNegyedor > utolsoFrissites && !betoltesFolyamatban)
            {
                utolsoFrissites = aktualisNegyedor;

                await Task.Delay(5000);

                await LoadOpenMeteo();
            }
        }

        private void ElozoIdojarasMentese()
        {
            if (hetnapos == null || hetnapos.current == null)
                return;

            string adat = hetnapos.current.time + " - " +
                  hetnapos.current.temperature_2m + " °C";

            korabbiAdatok.Insert(0, adat);

            aktualisElozmenyek.Items.Clear();

            foreach (string elem in korabbiAdatok)
            {
                aktualisElozmenyek.Items.Add(elem);
            }
        }

        private async Task LoadOpenMeteo()
        {
            if (betoltesFolyamatban)
                return;

            try
            {
                betoltesFolyamatban = true;

                hetnapos = await HetnaposService.GetHetnapos(hetnapos_url);

                if (hetnapos != null && hetnapos.current != null)
                {
                    aktualisFok.Content = "Hőmérséklet: " + hetnapos.current.temperature_2m + " °C";

                    aktualisCsapadek.Content = "Csapadék: " + hetnapos.current.precipitation + " mm";

                    aktualisIdo.Content = "Adat időpontja: " + hetnapos.current.time;

                    if (!betoltve)
                    {
                        List<string> napok = new List<string>();

                        foreach (var d in hetnapos.hourly.time)
                        {
                            napok.Add(d.Split('T')[0]);
                            ora.Items.Add(d.Split('T')[1]);
                        }

                        nap.ItemsSource = napok.Distinct().ToList();

                        nap.SelectedIndex = 0;
                        ora.SelectedIndex = 0;

                        betoltve = true;

                        getHo();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az időjárás lekérésekor: " + ex.Message);
            }
            finally
            {
                betoltesFolyamatban = false;
            }
        }

        private void getHo()
        {
            if (hetnapos != null)
            {
                try
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = hetnapos.hourly.temperature_2m[index] + "°C";
                    csapadek.Content = hetnapos.hourly.precipitation[index] + "mm";
                }
                catch (ArgumentOutOfRangeException ex)
                {

                }

            }
            
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            getHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            getHo();
        }
    }
}