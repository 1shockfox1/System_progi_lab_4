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
using Microsoft.AspNetCore.SignalR.Client;


namespace System_progi_lab_4
{
    
    public partial class MainWindow : Window
    {
        private HubConnection _hubConnection;
        private bool _isPaused = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeSignalR();
            
        }
        private async void InitializeSignalR()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("http://localhost:55684/clockHub")
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<DateTime>("ReceiveTime", (time) =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (!_isPaused)
                    {
                        TimeDisplay.Text = time.ToString("HH:mm:ss.fff");
                    }
                });
            });

            try
            {
                await _hubConnection.StartAsync();
                TimeDisplay.Text = "Connected";
            }
            catch (System.Exception ex)
            {
                TimeDisplay.Text = $"Error: {ex.Message}";
            }
        }

        private async void TogglePause(object sender, RoutedEventArgs e)
        {
            _isPaused = !_isPaused;
            PauseButton.Content = _isPaused ? "Возобновить" : "Пауза";

            if (!_isPaused)
            {
                await _hubConnection.InvokeAsync("RequestCurrentTime");
            }
        }

        protected override async void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
            }
            base.OnClosing(e);
        }
    }
}