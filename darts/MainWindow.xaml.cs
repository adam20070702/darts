using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Net.Http.Json;

namespace darts
{
    public class Player
    {
//        id	1
//name	"Phil Taylor"
//birth_date	"1960-08-10"
//world_ch_won	16
//profile_url	"https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)"
//image_url	"https://www.sulla.hu/Phil_Taylor.jpg"
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }
    }
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly string url = "http://darts.sulla.hu/darts/";    
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async Task LoadPlayers()
        {
            List<Player> jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
            datagrid.ItemsSource = jatekosok;

        }
        public void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (datagrid.SelectedItem is Player)
            { 
                Player p = datagrid.SelectedItem as Player;
                kep.Source = new BitmapImage(new Uri(p.image_url));
                nev.Content = p.name;
        }
        }

        private void UjJatekos_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Torles_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Modositas_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}