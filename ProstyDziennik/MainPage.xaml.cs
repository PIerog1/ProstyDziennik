namespace ProstyDziennik
{
    public partial class MainPage : ContentPage
    {
        string sciezkaDziennika => Path.Combine(
        FileSystem.Current.AppDataDirectory, "dziennik.txt");

        public MainPage()
        {
            InitializeComponent();
        }    
        async void OnDodajWpisClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(WpisEditor.Text))
            {
                await DisplayAlertAsync("Błąd", "Wpisz treść wpisu.", "OK");
                return;
            }

            // >>> Sekcja 3.2 — Format wpisu: [data godzina] Treść
            string wpis = $"[{DateTime.Now:dd.MM.yyyy HH:mm}] {WpisEditor.Text.Trim()}\n";

            // Dopisz na końcu pliku (nie nadpisuj!)
            await File.AppendAllTextAsync(sciezkaDziennika, wpis);

            WpisEditor.Text = "";
            await OdswiezDziennik();
        }


       
        async Task OdswiezDziennik()
        {
            if (File.Exists(sciezkaDziennika))
            {
                string tresc = await File.ReadAllTextAsync(sciezkaDziennika);

                if (!string.IsNullOrWhiteSpace(tresc))
                {
                    DziennikLabel.Text = tresc;
                    DziennikLabel.TextColor = Colors.Black;
                    return;
                }
            }

            DziennikLabel.Text = "(brak wpisów)";
            DziennikLabel.TextColor = Colors.Gray;
        }


        
        async void OnWyczyscDziennikClicked(object sender, EventArgs e)
        {
            if (!File.Exists(sciezkaDziennika))
            {
                await DisplayAlertAsync("Info", "Dziennik jest już pusty.", "OK");
                return;
            }

            bool potwierdzone = await DisplayAlertAsync(
                "Potwierdzenie",
                "Czy na pewno chcesz wyczyścić cały dziennik?",
                "Wyczyść", "Anuluj");

            if (potwierdzone)
            {
                // >>> Sekcja 3.4 — Usunięcie pliku
                File.Delete(sciezkaDziennika);
                await OdswiezDziennik();
            }
        }
    }
}
