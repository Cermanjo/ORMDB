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
        private readonly ObservableCollection<Car> MyCars;
        public MainWindow()
        {
            InitializeComponent();
            _db.Cars.Load();
            CarList.ItemsSource = _db.Cars.Local.ToObservableCollection();
        }
    }
}