using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        List<string> listaa = new List<string>();
        private ObservableCollection<DateTime> kalendar = new ObservableCollection<DateTime>();
        public class KalendarzDatum
        {
            public DateOnly Data { get; set; }
            public string Tytul { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (kalendarz.SelectedDate.HasValue)
            {
                DateTime wybrany = kalendarz.SelectedDate.Value;
                kalendar.Add(wybrany);
                listaa.Add(wybrany.ToString("dd/MM/yyyy"));
            }
        }
    }
}