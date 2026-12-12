using NeupauerPeterAus2.Managers;
using NeupauerPeterAus2.Models;
using NeupauerPeterAus2.UIModels;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NeupauerPeterAus2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UIManager uIManager = new UIManager();
        int gridDoubleClickIndex = -1;
        public MainWindow()
        {
            InitializeComponent();
            SetByValue(false);
            btnAddParcel.Visibility = Visibility.Visible;
            btnAddProperty.Visibility = Visibility.Visible;

        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCountParcel.Text, out int parcels) || parcels < 0 || !int.TryParse(txtCountProperties.Text, out int properties) || properties < 0 || !int.TryParse(txtPercentage.Text, out int overlap) || overlap < 0 || overlap > 100)
                {
                    throw new ArgumentException("Počty musia byť nezáporné čísla a prekrytie od 0 do 100.");
                }
                int numberParcel = txtCountParcel.Text == "" ? 0 : int.Parse(txtCountParcel.Text);
                int percentage = txtPercentage.Text == "" ? 0 : int.Parse(txtPercentage.Text);
                int numberProperty = txtCountProperties.Text == "" ? 0 : int.Parse(txtCountProperties.Text);
                SetByValue(false);
                datagrid.ItemsSource = null;

                uIManager.GenerateWithParam(numberParcel, numberProperty, percentage);

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void txtNumericOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (ControlInputGPS(txtBoxFind.Text))
                {
                    txtErrorFormat.Visibility = Visibility.Hidden;
                    if (uIManager.FindItem(txtBoxFind.Text, true))
                    {
                        datagrid.ItemsSource = uIManager.GetList();
                        SetByValue(true);
                        btnEditProperty.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    txtErrorFormat.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Find2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ControlInputGPS(txtBoxFind.Text))
                {
                    txtErrorFormat.Visibility = Visibility.Hidden;
                    if (uIManager.FindItem(txtBoxFind.Text, false))
                    {
                        SetByValue(true);
                        datagrid.ItemsSource = uIManager.GetList();
                        btnEditParcel.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    txtErrorFormat.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Find3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ControlInputGPS(txtBoxFind2.Text) && ControlInputGPS(txtBoxFind3.Text))
                {
                    txtErrorFormat.Visibility = Visibility.Hidden;
                    if (uIManager.FindAllItems(txtBoxFind2.Text, txtBoxFind3.Text))
                    {
                        SetByValue(true);
                        datagrid.ItemsSource = uIManager.GetList();
                    }
                }
                else
                {
                    txtErrorFormat.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool ControlInputGPS(string input)
        {

            string pattern = @"^[NS] \d{1,3}[.,]\d+; [EW] \d{1,3}[.,]\d+$";

            return Regex.IsMatch(input, pattern);
        }

        private void datagrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            gridDoubleClickIndex = datagrid.SelectedIndex;
            if (gridDoubleClickIndex < 0) return;
            if ((btnDelete1.IsVisible && btnDelete2.IsVisible) && checkBoxUpdate.IsChecked == true)
            {
                if (datagrid.SelectedItem is BaseContainerUI selectedPosition)
                {
                    txtBoxGPS1.Text = selectedPosition.GPSPosition1;
                    txtBoxGPS2.Text = selectedPosition.GPSPosition2;
                    txtBoxNumber.Text = selectedPosition.Number;
                    txtBoxDesc.Text = selectedPosition.Desc;
                }
            }
            else if ((!btnDelete1.IsVisible || !btnDelete2.IsVisible) && checkBoxUpdate.IsChecked == false)
            {

                uIManager.Delete(gridDoubleClickIndex);
                datagrid.ItemsSource = null;
                btnDelete1.Visibility = Visibility.Visible;
                btnDelete2.Visibility = Visibility.Visible;
            }
        }

        private void btnAddParcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ControlInputGPS(txtBoxGPS1.Text) || !ControlInputGPS(txtBoxGPS2.Text))
                {
                    throw new ArgumentException("Zadaj oba GPS body, napríklad N 48,1; E 17,1.");
                }
                if (txtBoxDesc.Text.Contains(';') || txtBoxDesc.Text.Contains('\n'))
                {
                    throw new ArgumentException("Popis nesmie obsahovať bodkočiarku ani nový riadok.");
                }
                if (ControlInputGPS(txtBoxGPS1.Text) && ControlInputGPS(txtBoxGPS2.Text))
                {
                    uIManager.InsertOne(txtBoxGPS1.Text, txtBoxGPS2.Text, txtBoxNumber.Text == "" ? 0 : int.Parse(txtBoxNumber.Text), txtBoxDesc.Text, true);
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAddProperty_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ControlInputGPS(txtBoxGPS1.Text) || !ControlInputGPS(txtBoxGPS2.Text))
                {
                    throw new ArgumentException("Zadaj oba GPS body, napríklad N 48,1; E 17,1.");
                }
                if (txtBoxDesc.Text.Contains(';') || txtBoxDesc.Text.Contains('\n'))
                {
                    throw new ArgumentException("Popis nesmie obsahovať bodkočiarku ani nový riadok.");
                }
                if (ControlInputGPS(txtBoxGPS1.Text) && ControlInputGPS(txtBoxGPS2.Text))
                {
                    uIManager.InsertOne(txtBoxGPS1.Text, txtBoxGPS2.Text, txtBoxNumber.Text == "" ? 0 : int.Parse(txtBoxNumber.Text), txtBoxDesc.Text, false);
                }

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnEditParcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (gridDoubleClickIndex < 0)
                {
                    throw new ArgumentException("Najprv dvojklikom vyber objekt na úpravu.");
                }
                if (!ControlInputGPS(txtBoxGPS1.Text) || !ControlInputGPS(txtBoxGPS2.Text))
                {
                    throw new ArgumentException("Zadaj oba GPS body, napríklad N 48,1; E 17,1.");
                }
                if (txtBoxDesc.Text.Contains(';') || txtBoxDesc.Text.Contains('\n'))
                {
                    throw new ArgumentException("Popis nesmie obsahovať bodkočiarku ani nový riadok.");
                }
                datagrid.ItemsSource = null;
                uIManager.Update(txtBoxGPS1.Text, txtBoxGPS2.Text, txtBoxNumber.Text == "" ? 0 : int.Parse(txtBoxNumber.Text), txtBoxDesc.Text, true, gridDoubleClickIndex);
                SetByValue(false);

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnEditProperty_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (gridDoubleClickIndex < 0)
                {
                    throw new ArgumentException("Najprv dvojklikom vyber objekt na úpravu.");
                }
                if (!ControlInputGPS(txtBoxGPS1.Text) || !ControlInputGPS(txtBoxGPS2.Text))
                {
                    throw new ArgumentException("Zadaj oba GPS body, napríklad N 48,1; E 17,1.");
                }
                if (txtBoxDesc.Text.Contains(';') || txtBoxDesc.Text.Contains('\n'))
                {
                    throw new ArgumentException("Popis nesmie obsahovať bodkočiarku ani nový riadok.");
                }
                datagrid.ItemsSource = null;
                uIManager.Update(txtBoxGPS1.Text, txtBoxGPS2.Text, txtBoxNumber.Text == "" ? 0 : int.Parse(txtBoxNumber.Text), txtBoxDesc.Text, false, gridDoubleClickIndex);
                SetByValue(false);

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                btnDelete1.Visibility = Visibility.Hidden;
                btnDelete2.Visibility = Visibility.Visible;
                txtWait.Visibility = Visibility.Visible;

                if (uIManager.FindToRemove(gpsToRemove.Text, true))
                {

                    datagrid.ItemsSource = uIManager.GetList();
                }
                else
                {
                    btnDelete1.Visibility = Visibility.Visible;
                    datagrid.ItemsSource = null;
                }
                txtWait.Visibility = Visibility.Hidden;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnGetAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtWait.Visibility = Visibility.Visible;
                uIManager.FindAll();
                datagrid.ItemsSource = uIManager.GetList();
                txtWait.Visibility = Visibility.Hidden;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtWait.Visibility = Visibility.Visible;

                uIManager.GetEverything();
                SetByValue(false);
                datagrid.ItemsSource = uIManager.GetList();
                txtWait.Visibility = Visibility.Hidden;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void SetByValue(bool value)
        {
            btnAddParcel.Visibility = Visibility.Visible;
            btnAddProperty.Visibility = Visibility.Visible;
            btnEditParcel.Visibility = value ? Visibility.Visible : Visibility.Hidden;
            btnEditProperty.Visibility = value ? Visibility.Visible : Visibility.Hidden;
            checkBoxUpdate.Visibility = value ? Visibility.Visible : Visibility.Hidden;
            checkBoxUpdate.IsChecked = false;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            btnDelete2.Visibility = Visibility.Hidden;
            btnDelete1.Visibility = Visibility.Visible;
            txtWait.Visibility = Visibility.Visible;

            if (uIManager.FindToRemove(gpsToRemove.Text, false))
            {
                datagrid.ItemsSource = uIManager.GetList();
            }
            else
            {
                btnDelete2.Visibility = Visibility.Visible;
                datagrid.ItemsSource = null;
            }
            txtWait.Visibility = Visibility.Hidden;

        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtWait.Visibility = Visibility.Visible;

                Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog { Filter = "CSV súbory (*.csv)|*.csv", FileName = "kataster.csv" };
                if (dialog.ShowDialog() == true) uIManager.Save(dialog.FileName);
                txtWait.Visibility = Visibility.Hidden;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtWait.Visibility = Visibility.Visible;
                Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog { Filter = "CSV súbory (*.csv)|*.csv" };
                if (dialog.ShowDialog() == true) uIManager.Load(dialog.FileName);
                txtWait.Visibility = Visibility.Hidden;

            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is System.IO.IOException)
            {
                MessageBox.Show(ex.Message, "Skontroluj zadané údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
