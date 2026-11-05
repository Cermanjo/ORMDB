using Microsoft.EntityFrameworkCore;
using ORMDB.Database;
using ORMDB.Models;
using System.Collections.ObjectModel;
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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CarDatabase _db = new CarDatabase();
        private Car? _selectedCar;

        public MainWindow()
        {
            InitializeComponent();
            RefreshCars();
        }

        private void CarList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedCar = CarList.SelectedItem as Car;
            if (_selectedCar is null)
            {
                return;
            }

            BrandTextBox.Text = _selectedCar.Brand;
            CarModelTextBox.Text = _selectedCar.CarModel;
        }

        private void AddCarButton_Click(object sender, RoutedEventArgs e)
        {
            var brand = BrandTextBox.Text.Trim();
            var carModel = CarModelTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(carModel))
            {
                MessageBox.Show("Vyplňte značku i model auta.", "Chybějící údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _db.Cars.Add(new Car { Brand = brand, CarModel = carModel });
                _db.SaveChanges();
                RefreshCars();
                BrandTextBox.Clear();
                CarModelTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Auto se nepodařilo uložit: {ex.Message}", "Chyba při ukládání", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditCarButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCar is null)
            {
                MessageBox.Show("Nejprve vyberte auto v seznamu.", "Není vybráno auto", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var brand = BrandTextBox.Text.Trim();
            var carModel = CarModelTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(carModel))
            {
                MessageBox.Show("Vyplňte značku i model auta.", "Chybějící údaje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var car = _db.Cars.SingleOrDefault(item => item.ID == _selectedCar.ID);
                if (car is null)
                {
                    MessageBox.Show("Vybrané auto už v databázi není.", "Auto nebylo nalezeno", MessageBoxButton.OK, MessageBoxImage.Warning);
                    RefreshCars();
                    return;
                }

                car.Brand = brand;
                car.CarModel = carModel;
                _db.SaveChanges();
                RefreshCars();
                BrandTextBox.Clear();
                CarModelTextBox.Clear();
                _selectedCar = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Změny se nepodařilo uložit: {ex.Message}", "Chyba při úpravě", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteCarButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCar is null)
            {
                MessageBox.Show("Nejprve vyberte auto v seznamu.", "Není vybráno auto", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Opravdu chcete smazat auto {_selectedCar.Brand} {_selectedCar.CarModel}?",
                "Potvrzení smazání",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                var car = _db.Cars.SingleOrDefault(item => item.ID == _selectedCar.ID);
                if (car is null)
                {
                    MessageBox.Show("Vybrané auto už v databázi není.", "Auto nebylo nalezeno", MessageBoxButton.OK, MessageBoxImage.Warning);
                    RefreshCars();
                    return;
                }

                _db.Cars.Remove(car);
                _db.SaveChanges();
                RefreshCars();
                BrandTextBox.Clear();
                CarModelTextBox.Clear();
                _selectedCar = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Auto se nepodařilo smazat: {ex.Message}", "Chyba při mazání", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshCars()
        {
            CarList.ItemsSource = _db.Cars.AsNoTracking().ToList();
        }
    }
}