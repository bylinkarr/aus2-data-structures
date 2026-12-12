using NeupauerPeterAUS.Managers;
using NeupauerPeterAUS.Models;
using NeupauerPeterAUS.UIModels;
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

namespace NeupauerPeterAUS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UIManager uIManager = new UIManager();
        int gridDoubleClickIndex = -1;
        int grid2DoubleClickIndex = -1;
        string ecv = "";
        int id = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                uIManager.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uloženie databázy", MessageBoxButton.OK, MessageBoxImage.Error);
                e.Cancel = true;
                return;
            }
            uIManager.Close();
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(customers.Text, out int count) || count < 0)
                {
                    throw new ArgumentException("Zadaj nezáporný počet zákazníkov.");
                }
                uIManager.GenereteData(int.Parse(customers.Text));

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LoadToBox_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> list1 = uIManager.GetListHeap();
                List<string> list2 = uIManager.GetListOfHashId();
                List<string> list3 = uIManager.GetListOfHashECV();
                ListBox1.ItemsSource = list1;
                ListBox2.ItemsSource = list2;
                ListBox3.ItemsSource = list3;
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FindBzID_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uIManager.FindByID(int.Parse(IdFind.Text));
                datagrid.ItemsSource = uIManager.GetList();
                if (uIManager.GetList().Count > 0)
                {
                    datagrid2.ItemsSource = uIManager.GetList()[0].ServiceVisit;
                }
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FindByECV_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uIManager.FindByECV(ECVFind.Text);
                datagrid.ItemsSource = uIManager.GetList();
                if (uIManager.GetList().Count > 0)

                    datagrid2.ItemsSource = uIManager.GetList()[0].ServiceVisit;
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text) || NameBox.Text.Length > 15 || string.IsNullOrWhiteSpace(SurNameBox.Text) || SurNameBox.Text.Length > 20 || string.IsNullOrWhiteSpace(ECVBox.Text) || ECVBox.Text.Length > 10)
                {
                    throw new ArgumentException("Vyplň meno (15), priezvisko (20) a EČV (10 znakov).");
                }
                if (uIManager.Add(NameBox.Text, SurNameBox.Text, ECVBox.Text))
                {
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    ecv = "";
                    id = 0;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddVisitById_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DateTime.TryParseExact(DateBox.Text, "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _) || !double.TryParse(PriceBox.Text, out double price) || !double.IsFinite(price) || price < 0 || DescBox.Text.Length > 20)
                {
                    throw new ArgumentException("Skontroluj dátum (dd/MM/yyyy HH:mm:ss), nezápornú cenu a popis do 20 znakov.");
                }
                if (uIManager.AddServiceById(int.Parse(IdBoxAdd.Text), new UIModels.ServiceVisitUI(DateBox.Text, double.Parse(PriceBox.Text), DescBox.Text)))
                {
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    IdBoxAdd.Text = "";
                }
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void datagrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (datagrid.SelectedItem is UIModels.CustomerUI selectedPosition)
            {
                NameBox.Text = selectedPosition.Name;
                SurNameBox.Text = selectedPosition.SurName;
                ECVBox.Text = selectedPosition.ECV;
                ecv = selectedPosition.ECV;
                id = selectedPosition.ID;
            }
            gridDoubleClickIndex = -1;
        }

        private void datagrid2_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            gridDoubleClickIndex = datagrid.SelectedIndex;
            if (datagrid2.SelectedItem is UIModels.ServiceVisitUI selectedPosition)
            {
                DateBox.Text = selectedPosition.Date.ToString("dd/MM/yyyy HH:mm:ss");
                PriceBox.Text = selectedPosition.Price.ToString();
                DescBox.Text = selectedPosition.Desc;
                grid2DoubleClickIndex = selectedPosition.Position - 1;
            }
        }

        private void AddVisitByEcv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DateTime.TryParseExact(DateBox.Text, "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _) || !double.TryParse(PriceBox.Text, out double price) || !double.IsFinite(price) || price < 0 || DescBox.Text.Length > 20)
                {
                    throw new ArgumentException("Skontroluj dátum (dd/MM/yyyy HH:mm:ss), nezápornú cenu a popis do 20 znakov.");
                }
                if (uIManager.AddServiceByECV(EcvBoxAdd.Text, new UIModels.ServiceVisitUI(DateBox.Text, double.Parse(PriceBox.Text), DescBox.Text)))
                {
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    EcvBoxAdd.Text = "";
                    ecv = "";
                    id = 0;
                }
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text) || NameBox.Text.Length > 15 || string.IsNullOrWhiteSpace(SurNameBox.Text) || SurNameBox.Text.Length > 20 || string.IsNullOrWhiteSpace(ECVBox.Text) || ECVBox.Text.Length > 10)
                {
                    throw new ArgumentException("Vyplň meno (15), priezvisko (20) a EČV (10 znakov).");
                }
                if (uIManager.GetList().Count > 0)
                {
                    CustomerUI customerUI = uIManager.GetList()[0];
                    customerUI.Name = NameBox.Text;
                    customerUI.SurName = SurNameBox.Text;
                    customerUI.ECV = ECVBox.Text;
                    customerUI.OldEcv = ECVFind.Text == "" ? ecv : ECVFind.Text;
                    customerUI.ID = IdFind.Text == "" ? id : int.Parse(IdFind.Text);
                    if (ecv != ECVBox.Text)
                    {
                        customerUI.ChangedECV = true;
                    }
                    if (grid2DoubleClickIndex != -1)
                    {
                        customerUI.ServiceVisit[grid2DoubleClickIndex] = new UIModels.ServiceVisitUI(DateBox.Text, double.Parse(PriceBox.Text), DescBox.Text);
                    }
                    if (uIManager.Update(customerUI))
                    {
                        NameBox.Text = "";
                        SurNameBox.Text = "";
                        ECVBox.Text = "";
                        DateBox.Text = "";
                        PriceBox.Text = "";
                        DescBox.Text = "";
                        ecv = "";
                        id = 0;
                    }
                }
                gridDoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                datagrid.ItemsSource = null;
                datagrid2.ItemsSource = null;
                grid2DoubleClickIndex = -1;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uIManager.Save();

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemVisitId_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (uIManager.RemoveItemById(int.Parse(IdFind.Text), grid2DoubleClickIndex))
                {
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    ecv = "";
                    id = 0;
                    ECVFind.Text = "";
                    IdFind.Text = "";
                    grid2DoubleClickIndex = -1;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemVisitEcv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (uIManager.RemoveItemByEcv(ECVFind.Text, grid2DoubleClickIndex))
                {
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    ecv = "";
                    id = 0;
                    ECVFind.Text = "";
                    IdFind.Text = "";
                    grid2DoubleClickIndex = -1;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemoveEcv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (uIManager.RemoveECV(ECVFind.Text))
                {
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    ecv = "";
                    id = 0;
                    ECVFind.Text = "";
                    IdFind.Text = "";

                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemoveID_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (uIManager.RemoveId(int.Parse(IdFind.Text)))
                {
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    NameBox.Text = "";
                    SurNameBox.Text = "";
                    ECVBox.Text = "";
                    DateBox.Text = "";
                    PriceBox.Text = "";
                    DescBox.Text = "";
                    ecv = "";
                    id = 0;
                    ECVFind.Text = "";
                    IdFind.Text = "";
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
