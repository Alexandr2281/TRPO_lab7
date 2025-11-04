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
using TRPO_lab7.pages;

namespace TRPO_lab7.windows
{
    /// <summary>
    /// Логика взаимодействия для configuration_window.xaml
    /// </summary>
    public partial class configuration_window : Window
    {
        public int methodology = 0;
        public configuration_window()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            TransmittedValues transmittedValues = new TransmittedValues();
            transmittedValues.insertvalues(methodology);
            Close();
        }
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null)
            {
                switch (rb.Content)
                {
                    case "Коэффициент автономии":
                        methodology = 1;
                        break;
                    case "Показатели рентабельности":
                        methodology = 2;
                        break;
                    case "Оборотность активов":
                        methodology = 3;
                        break;
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            
            TransmittedValues transmittedValues = new TransmittedValues();
            transmittedValues.insertvalues(methodology);
            Close();
            
        }
    }
}
