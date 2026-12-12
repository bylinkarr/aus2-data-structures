using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Sem2_Neupauer.Managers;
using Sem2_Neupauer.UIModels;

namespace Sem2_Neupauer
{
    public partial class MainWindow : Window
    {
        private UIManager uiManager;
        private bool Busy = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeManager(GetDataPath());
        }

        private void InitializeManager(string dataPath)
        {
            try
            {
                uiManager = new UIManager(dataPath);
                DatabasePath.Text = "Databáza: " + uiManager.DataPath;
            }
            catch (Exception error)
            {
                MessageBox.Show(this, "Databázu sa nepodarilo otvoriť. " + error.Message, "Databáza POI");
                Close();
            }
        }

        private string GetDataPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AUS2", "PersistentPoi");
        }

        private bool ReadGPS(TextBox latitudeBox, TextBox longitudeBox, out double latitude, out double longitude)
        {
            bool first = double.TryParse(latitudeBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out latitude);
            bool second = double.TryParse(longitudeBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out longitude);
            if (!first || !second || (double.IsNaN(latitude) || double.IsInfinity(latitude)) || (double.IsNaN(longitude) || double.IsInfinity(longitude)) || latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
            {
                MessageBox.Show(this, "Zadaj platnú šírku od -90 do 90 a dĺžku od -180 do 180. Použi desatinnú bodku.");
                return false;
            }

            return true;
        }

        private bool ReadID(out int id)
        {
            if (!int.TryParse(HladaneID.Text, out id) || id <= 0)
            {
                MessageBox.Show(this, "Zadaj kladné celé ID.");
                return false;
            }

            return true;
        }

        private async void FindByGPS_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            double latitude;
            double longitude;
            if (!ReadGPS(HladanaSirka, HladanaDlzka, out latitude, out longitude))
            {
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Vyhľadávanie podľa GPS";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.FindItem(latitude, longitude);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void FindByID_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            int id;
            if (!ReadID(out id))
            {
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Vyhľadávanie podľa ID";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.FindByID(id);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Insert_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            double latitude;
            double longitude;
            if (!ReadGPS(SirkaBodu, DlzkaBodu, out latitude, out longitude))
            {
                return;
            }

            string name = NazovBodu.Text;
            string description = PopisBodu.Text;
            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Vkladanie bodu";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.InsertOne(name, description, latitude, longitude);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            if (!(PoiGrid.SelectedItem is POIUI selected))
            {
                return;
            }

            string name = NazovBodu.Text;
            string description = PopisBodu.Text;
            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Úprava bodu";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.Update(selected.Id, name, description);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            int id;
            if (!ReadID(out id))
            {
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Vymazanie bodu";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.Delete(id);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            int number;
            if (!int.TryParse(PocetBodov.Text, out number) || number < 0)
            {
                MessageBox.Show(this, "Zadaj nezáporný celý počet bodov.");
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Generovanie bodov";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.GenerateWithParam(number);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV súbor (*.csv)|*.csv";
            dialog.DefaultExt = ".csv";
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Export CSV";
            try
            {
                await Task.Run(() =>
                {
                    uiManager.Save(dialog.FileName);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV súbor (*.csv)|*.csv";
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Import CSV";
            try
            {
                int count = 0;
                await Task.Run(() =>
                {
                    count = uiManager.Load(dialog.FileName);
                });
                PoiGrid.ItemsSource = uiManager.GetList();
                PoiGroup.Header = "Výsledky (" + PoiGrid.Items.Count + ")";
                MessageBox.Show(this, "Import dokončený. Pridaných bodov: " + count + ". Body vyhľadaj podľa ID alebo GPS.", "Databáza POI");
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private void PoiGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PoiGrid.SelectedItem is POIUI selected)
            {
                NazovBodu.Text = selected.Name;
                PopisBodu.Text = selected.Description;
                SirkaBodu.Text = selected.Latitude;
                DlzkaBodu.Text = selected.Longitude;
                HladaneID.Text = selected.Id.ToString(CultureInfo.InvariantCulture);
                HladanaSirka.Text = selected.Latitude;
                HladanaDlzka.Text = selected.Longitude;
                SirkaBodu.IsReadOnly = true;
                DlzkaBodu.IsReadOnly = true;
                InsertButton.IsEnabled = false;
                UpdateButton.IsEnabled = true;
                EditInfo.Text = "Úprava ID " + selected.Id + ". ID a GPS sa nemenia.";
            }
            else
            {
                ClearForm();
            }
        }

        private void ClearForm()
        {
            NazovBodu.Text = "";
            PopisBodu.Text = "";
            SirkaBodu.Text = "";
            DlzkaBodu.Text = "";
            SirkaBodu.IsReadOnly = false;
            DlzkaBodu.IsReadOnly = false;
            InsertButton.IsEnabled = true;
            UpdateButton.IsEnabled = false;
            EditInfo.Text = "* Povinný údaj. Súradnice zapisuj s bodkou.";
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            PoiGrid.SelectedItem = null;
            ClearForm();
        }

        private async void ShowFile_Click(object sender, RoutedEventArgs e)
        {
            if (Busy || uiManager == null)
            {
                return;
            }

            List<string> list = null;
            Busy = true;
            MainTabs.IsEnabled = false;
            Title = "Databáza POI — Načítanie všetkých súborov";
            try
            {
                await Task.Run(() =>
                {
                    list = uiManager.GetAllFileContents();
                });
                if (list != null)
                {
                    FileContents.Text = string.Join("\n", list);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Databáza POI");
            }
            finally
            {
                Busy = false;
                MainTabs.IsEnabled = true;
                Title = "Databáza POI";
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (Busy)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Počkaj na dokončenie prebiehajúcej operácie.");
                return;
            }

            if (uiManager == null)
            {
                return;
            }

            try
            {
                uiManager.Save();
            }
            catch (Exception error)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Uloženie databázy zlyhalo. " + error.Message + " Okno zostáva otvorené, uloženie môžeš zopakovať.");
            }
        }
    }
}
