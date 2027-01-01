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

namespace Indicator.Controls
{
    /// <summary>
    /// Interaktionslogik für OperationIndicator.xaml
    /// </summary>
    public partial class OperationIndicator : UserControl
    {
        public OperationIndicator()
        {
            InitializeComponent();

            Loaded += OperationIndicator_Loaded;
        }

        private async void OperationIndicator_Loaded(object sender, RoutedEventArgs e)
        {
            while (true)
            {
                IndicatorEllipse.Fill = Brushes.Yellow;
                await Task.Delay(500);

                IndicatorEllipse.Fill = Brushes.Red;
                await Task.Delay(500);

                IndicatorEllipse.Fill = Brushes.Green;
                await Task.Delay(500);
            }
        }
    }
}