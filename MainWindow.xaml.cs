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
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OpenMeteoWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        String hetnapos_url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async Task LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnapos_url);
            if (hetnapos != null)
            {
                List<String> napok = new List<String>();
                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    ora.Items.Add(d.Split("T")[1]);
                }
                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                getHo();
            }
            //MessageBox.Show("Hajnali hő: " + data.hourly.temperature_2m[0]);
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