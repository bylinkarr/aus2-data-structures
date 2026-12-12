using Sem1_Neupauer.Managers;
using Sem1_Neupauer.Models;
using Sem1_Neupauer.UIModels;
using Microsoft.Win32;
using System;
using System.IO;
using Microsoft.VisualBasic.FileIO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Sem1_Neupauer
{
    public partial class MainWindow : Window
    {
        private UIManager uiManager = new UIManager();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void InitializeTree_Click(object sender, RoutedEventArgs e)
        {
            TreeType treeType;
            if (KDTreeOption.IsChecked == true)
            {
                treeType = TreeType.KDTree;
            }
            else if (QuadTreeOption.IsChecked == true)
            {
                treeType = TreeType.QuadTree;
            }
            else if (QKDTreeOption.IsChecked == true)
            {
                treeType = TreeType.QuadWithKDTree;
            }
            else
            {
                MessageBox.Show("Vyber dátovú štruktúru.");
                return;
            }

            uiManager.InitializeTree(treeType);
            TreeSelectionPanel.IsEnabled = false;
            GeneratePanel.IsEnabled = true;
            DataPanel.IsEnabled = true;
            FormsPanel.IsEnabled = true;
        }

        private async void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PocetBodov.Text, out int number) || number < 0)
            {
                MessageBox.Show("Zadaj nezáporný počet bodov.");
                return;
            }

            try
            {
                MainGrid.IsEnabled = false;
                Title = "Priestorové POI – generovanie";
                await Task.Run(() => uiManager.GenerateWithParam(number));
                PoiGrid.ItemsSource = uiManager.GetList();
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message);
            }
            finally
            {
                MainGrid.IsEnabled = true;
                Title = "Priestorové POI";
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV súbor (*.csv)|*.csv";
            dialog.DefaultExt = ".csv";
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                MainGrid.IsEnabled = false;
                Title = "Priestorové POI – ukladanie";
                await Task.Run(() => uiManager.Save(dialog.FileName));
            }
            catch (IOException error)
            {
                MessageBox.Show("Súbor sa nepodarilo uložiť. " + error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                MessageBox.Show("Nemáš prístup na uloženie súboru. " + error.Message);
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message);
            }
            finally
            {
                MainGrid.IsEnabled = true;
                Title = "Priestorové POI";
            }
        }

        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV súbor (*.csv)|*.csv";
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                MainGrid.IsEnabled = false;
                Title = "Priestorové POI – načítanie";
                await Task.Run(() => uiManager.Load(dialog.FileName));
                PoiGrid.ItemsSource = uiManager.GetList();
            }
            catch (MalformedLineException error)
            {
                MessageBox.Show("CSV má nesprávny formát na riadku " + error.LineNumber + ".");
            }
            catch (FormatException error)
            {
                MessageBox.Show("CSV má nesprávny formát. " + error.Message);
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message);
            }
            catch (IOException error)
            {
                MessageBox.Show("Súbor sa nepodarilo načítať. " + error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                MessageBox.Show("Nemáš prístup na načítanie súboru. " + error.Message);
            }
            finally
            {
                MainGrid.IsEnabled = true;
                Title = "Priestorové POI";
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            uiManager.FindAll();
            PoiGrid.ItemsSource = uiManager.GetList();
        }
        private void FindByGPS_Click(object sender, RoutedEventArgs e)
        {
            double latitude = double.Parse(HladanaSirka.Text);
            double longitude = double.Parse(HladanaDlzka.Text);
            if (ControlInputGPS(latitude, longitude))
            {
                uiManager.FindItem(latitude, longitude);
                PoiGrid.ItemsSource = uiManager.GetList();
            }
        }

        private void FindInRadius_Click(object sender, RoutedEventArgs e)
        {
            double latitude = double.Parse(HladanaSirka.Text);
            double longitude = double.Parse(HladanaDlzka.Text);
            if (ControlInputGPS(latitude, longitude))
            {
                double radius = double.Parse(Polomer.Text);
                if (double.IsNaN(radius) || double.IsInfinity(radius) || radius < 0)
                {
                    MessageBox.Show("Zadaj nezáporný polomer v metroch.");
                    return;
                }

                uiManager.FindInRadius(latitude, longitude, radius);
                PoiGrid.ItemsSource = uiManager.GetList();
            }
        }

        private void FindByName_Click(object sender, RoutedEventArgs e)
        {
            double latitude = double.Parse(HladanaSirka.Text);
            double longitude = double.Parse(HladanaDlzka.Text);
            double latitude2 = double.Parse(HladanaSirka2.Text);
            double longitude2 = double.Parse(HladanaDlzka2.Text);
            if (ControlInputGPS(latitude, longitude) && ControlInputGPS(latitude2, longitude2))
            {
                uiManager.FindByName(HladanyNazov.Text, latitude, longitude, latitude2, longitude2);
                PoiGrid.ItemsSource = uiManager.GetList();
            }
        }

        private void Insert_Click(object sender, RoutedEventArgs e)
        {
            double latitude = double.Parse(SirkaBodu.Text);
            double longitude = double.Parse(DlzkaBodu.Text);
            if (ControlInputPOI() && ControlInputGPS(latitude, longitude))
            {
                uiManager.InsertOne(NazovBodu.Text, PopisBodu.Text, AdresaBodu.Text, latitude, longitude);
                PoiGrid.ItemsSource = uiManager.GetList();
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            int index = PoiGrid.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Vyber bod na úpravu.");
                return;
            }

            double latitude = double.Parse(SirkaBodu.Text);
            double longitude = double.Parse(DlzkaBodu.Text);
            if (ControlInputPOI() && ControlInputGPS(latitude, longitude))
            {
                uiManager.Update(NazovBodu.Text, PopisBodu.Text, AdresaBodu.Text, latitude, longitude, index);
                PoiGrid.ItemsSource = uiManager.GetList();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            int index = PoiGrid.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Vyber bod na vymazanie.");
                return;
            }

            uiManager.Delete(index);
            PoiGrid.ItemsSource = uiManager.GetList();
        }

        private bool ControlInputPOI()
        {
            if (string.IsNullOrWhiteSpace(NazovBodu.Text))
            {
                MessageBox.Show("Zadaj názov bodu.");
                return false;
            }

            return true;
        }

        private bool ControlInputGPS(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude < -90 || latitude > 90)
            {
                MessageBox.Show("Zadaj šírku od -90 do 90.");
                return false;
            }

            if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude < -180 || longitude > 180)
            {
                MessageBox.Show("Zadaj dĺžku od -180 do 180.");
                return false;
            }

            return true;
        }

        private void PoiGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PoiGrid.SelectedItem is POIUI selectedItem)
            {
                NazovBodu.Text = selectedItem.Name;
                PopisBodu.Text = selectedItem.Description;
                AdresaBodu.Text = selectedItem.Address;
                SirkaBodu.Text = selectedItem.Latitude;
                DlzkaBodu.Text = selectedItem.Longitude;
            }
            else
            {
                NazovBodu.Text = string.Empty;
                PopisBodu.Text = string.Empty;
                AdresaBodu.Text = string.Empty;
                SirkaBodu.Text = string.Empty;
                DlzkaBodu.Text = string.Empty;
            }
        }
    }
}
