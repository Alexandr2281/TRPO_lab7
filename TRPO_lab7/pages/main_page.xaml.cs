using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TRPO_lab7.windows;

namespace TRPO_lab7.pages
{
    /// <summary>
    /// Логика взаимодействия для main_page.xaml
    /// </summary>
    public partial class main_page : Page
    {
        public main_page()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            configuration_window configuration_Window = new configuration_window();
            configuration_Window.ShowDialog();

            int methodology = -1;
            TransmittedValues transmittedValues = new TransmittedValues();
            transmittedValues.updatevalues(ref methodology);
            
            if (methodology == 1)
            {
                entry_autonomy_coefficient entry_Autonomy_Coefficient = new entry_autonomy_coefficient();
                NavigationService.Navigate(entry_Autonomy_Coefficient);

            }
            if (methodology == 2)
            {
                entry_profitability_indicators entry_Profitability_Indicators = new entry_profitability_indicators();
                NavigationService.Navigate(entry_Profitability_Indicators);
            }
            if (methodology == 3)
            {
                entru_asset_turnover entru_Asset_Turnover  = new entru_asset_turnover();
                NavigationService.Navigate(entru_Asset_Turnover);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            history history = new history();
            NavigationService.Navigate(history);

        }
    }
}
