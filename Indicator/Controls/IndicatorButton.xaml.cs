using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// Interaktionslogik für IndicatorButton.xaml
    /// </summary>
    public partial class IndicatorButton : Button
    {
        private CancellationTokenSource? _cancellationTokenSource;

        public IndicatorButton()
        {
            InitializeComponent();

            Loaded += IndicatorButton_Loaded;
            Unloaded += IndicatorButton_Unloaded;
        }

        private async void IndicatorButton_Loaded(object sender, RoutedEventArgs e)
        {
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    Background = Brushes.Green;
                    await Task.Delay(500, _cancellationTokenSource.Token);

                    Background = Brushes.Yellow;
                    await Task.Delay(500, _cancellationTokenSource.Token);

                    Background = Brushes.Red;
                    await Task.Delay(500, _cancellationTokenSource.Token);
                }
            }
            catch (OperationCanceledException)
            {
                // Animation stopped
            }
        }

        private void IndicatorButton_Unloaded(object sender, RoutedEventArgs e)
        {
            _cancellationTokenSource?.Cancel();
        }
    }
}