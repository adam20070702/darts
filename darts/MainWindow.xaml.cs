using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace darts
{
    public class Player
    {
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }
    }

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
            if (datagrid.SelectedItem is Player p)
            {
                nev.Content = p.name;
                txtName.Text = p.name;
                txtBirthDate.Text = p.birth_date;
                txtWorldCh.Text = p.world_ch_won.ToString();
                txtProfileUrl.Text = p.profile_url;
                txtImageUrl.Text = p.image_url;

                try
                {
                    kep.Source = new BitmapImage(new Uri(p.image_url));
                }
                catch
                {
                    kep.Source = null;
                }
            }
        }

        private async void UjJatekos_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtWorldCh.Text, out int vbCimek))
            {
                MessageBox.Show("A világbajnoki címek száma csak egész szám lehet!");
                return;
            }

            Player player = new Player
            {
                id = 0,
                name = txtName.Text,
                birth_date = txtBirthDate.Text,
                world_ch_won = vbCimek,
                profile_url = txtProfileUrl.Text,
                image_url = txtImageUrl.Text
            };

            var response = await client.PostAsJsonAsync(url, player);
            if (response.IsSuccessStatusCode)
            {
                await LoadPlayers();
            }
            else
            {
                MessageBox.Show($"Hiba a létrehozáskor: {response.StatusCode}");
            }
        }

        private async void Modositas_Click(object sender, RoutedEventArgs e)
        {
            if (datagrid.SelectedItem is Player p)
            {
                if (!int.TryParse(txtWorldCh.Text, out int vbCimek))
                {
                    MessageBox.Show("A világbajnoki címek száma csak egész szám lehet!");
                    return;
                }

                Player modositott = new Player
                {
                    id = p.id,
                    name = txtName.Text,
                    birth_date = txtBirthDate.Text,
                    world_ch_won = vbCimek,
                    profile_url = txtProfileUrl.Text,
                    image_url = txtImageUrl.Text
                };

                var response = await client.PutAsJsonAsync($"{url}{p.id}", modositott);
                if (response.IsSuccessStatusCode)
                {
                    await LoadPlayers();
                }
                else
                {
                    MessageBox.Show($"Hiba a módosításkor: {response.StatusCode}");
                }
            }
            else
            {
                MessageBox.Show("Előbb válassz ki egy játékost a táblázatból!");
            }
        }

        private async void Torles_Click(object sender, RoutedEventArgs e)
        {
            if (datagrid.SelectedItem is Player p)
            {
                var response = await client.DeleteAsync($"{url}{p.id}");
                if (response.IsSuccessStatusCode)
                {
                    kep.Source = null;
                    nev.Content = "";
                    txtName.Clear();
                    txtBirthDate.Clear();
                    txtWorldCh.Clear();
                    txtProfileUrl.Clear();
                    txtImageUrl.Clear();
                    await LoadPlayers();
                }
                else
                {
                    MessageBox.Show($"Hiba a törléskor: {response.StatusCode}");
                }
            }
            else
            {
                MessageBox.Show("Előbb válassz ki egy játékost a táblázatból!");
            }
        }
    }
}