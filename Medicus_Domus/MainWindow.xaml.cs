using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace Medicus_Domus
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient ApiClient = new()
        {
            BaseAddress = new Uri("http://localhost:5063/")
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await PatientenLadenAsync();
        }

        private async Task PatientenLadenAsync()
        {
            try
            {
                txtStatus.Text = "Patienten werden geladen ...";
                var patienten = await ApiClient.GetFromJsonAsync<List<Patient>>("api/patients");
                dgvPatienten.ItemsSource = patienten ?? [];
                txtStatus.Text = $"{dgvPatienten.Items.Count} Patienten geladen";
            }
            catch (HttpRequestException)
            {
                txtStatus.Text = "Backend nicht erreichbar. Läuft der Server auf Port 5063?";
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Fehler beim Laden: {ex.Message}";
            }
        }

        private async void btnPatSpeichern_Click(object sender, RoutedEventArgs e)
        {
            var patient = new Patient
            {
                PatientNr = txtPatNr.Text.Trim(),
                Name = txtPatName.Text.Trim(),
                Anschrift = txtPatAnschrift.Text.Trim()
            };

            if (string.IsNullOrWhiteSpace(patient.Name))
            {
                MessageBox.Show("Bitte mindestens den Namen eingeben.", "Eingabe prüfen", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                txtStatus.Text = "Patient wird gespeichert ...";
                using var response = await ApiClient.PostAsJsonAsync("api/patients", patient);
                response.EnsureSuccessStatusCode();
                await PatientenLadenAsync();
                txtStatus.Text = "Patient wurde gespeichert";
            }
            catch (HttpRequestException ex)
            {
                txtStatus.Text = $"Speichern fehlgeschlagen: {ex.Message}";
            }
        }

        private void dgvPatienten_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvPatienten.SelectedItem is not Patient patient)
                return;

            txtPatNr.Text = patient.PatientNr;
            txtPatName.Text = patient.Name;
            txtPatAnschrift.Text = patient.Anschrift;
        }

        private void btnPatNeu_Click(object sender, RoutedEventArgs e)
        {
            txtPatNr.Clear();
            txtPatName.Clear();
            txtPatAnschrift.Clear();
            dgvPatienten.SelectedItem = null;
            txtStatus.Text = "Neue Patientendaten bereit";
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var index = button == btnNavPatienten ? 0 : button == btnNavLeistungen ? 1 : button == btnNavAbrechnung ? 2 : 3;
            foreach (TabItem tab in mainTabControl.Items)
                tab.Visibility = Visibility.Visible;

            mainTabControl.SelectedIndex = index;
        }

        public sealed class Patient
        {
            public string PatientNr { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Anschrift { get; set; } = string.Empty;
        }

        private void btnAdminSpeichern_Click(object sender, RoutedEventArgs e) { }
        private void Abrechnungsart_Changed(object sender, RoutedEventArgs e) { }
        private void cmbAbrechnungPatient_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void btnBefundAnhaengen_Click(object sender, RoutedEventArgs e) { }
        private void btnLeistungHinzufuegen_Click(object sender, RoutedEventArgs e) { }
        private void btnRechnungKasse_Click(object sender, RoutedEventArgs e) { }
        private void btnRechnungPatient_Click(object sender, RoutedEventArgs e) { }
    }
}