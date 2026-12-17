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
using Microsoft.Extensions.Configuration;

namespace WpfDataImporter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            IdResult.Text = "";
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            IdButtonImport.IsEnabled = false;
            try
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build();
                AccessSsisImporter importer = new AccessSsisImporter(configuration);
                IdResult.Text = "Starting import...";
                var result = await importer.RunAccessImport("C:\\erikAdm\\bokföring\\AB2026\\AdminDBProd.mdb");
                IdResult.Text = $"Resultat:{result.Success} Meddelande: {result.Message}";
            }
            catch (Exception ex)
            {
                IdResult.Text = $"Fel vid import: {ex.Message}";
            }
            finally
            {
                IdButtonImport.IsEnabled = true;
            }   
        }
    }
}