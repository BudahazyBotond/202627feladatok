using Gyogyfurdo_lib;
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

namespace Gyogyfurdo_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ApiService api;
        List<DataItem> all;

        public MainWindow()
        {
            InitializeComponent();
            APIInit();
        }
        public async void APIInit()
        {
            api = new();
            all = await api.GetAllAsync();

        }

        public void MegyeInit()
        {
            if (all.Count > 0)
            {
                MegyeListBox.ItemsSource = all.Select(x=>x.Megye).ToArray();
            }
            else
            {
                MegyeListBox.ItemsSource = "szar";
            }
        }

        private void MegyeListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}