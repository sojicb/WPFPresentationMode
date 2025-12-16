using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using WinForms = System.Windows.Forms;

namespace BozicniVojnikHologram
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Create the full-screen player window
            var playerWindow = new PlayerWindow
            {
                WindowStyle = WindowStyle.None,
                ResizeMode = ResizeMode.NoResize,
                Background = System.Windows.Media.Brushes.Black
            };

            // Try to move the player window to a secondary monitor if available
            var screens = WinForms.Screen.AllScreens;
            var secondaryScreen = screens.FirstOrDefault(s => !s.Primary);

            if (secondaryScreen != null)
            {
                // Place the player on the secondary screen, filling its working area
                var area = secondaryScreen.WorkingArea;
                playerWindow.WindowStartupLocation = WindowStartupLocation.Manual;
                playerWindow.Left = area.Left;
                playerWindow.Top = area.Top;
                playerWindow.Width = area.Width;
                playerWindow.Height = area.Height;
                playerWindow.WindowState = WindowState.Normal;
                playerWindow.Topmost = false; // allow minimizing / alt-tabbing
            }
            else
            {
                // Fall back to full-screen on primary monitor
                playerWindow.WindowState = WindowState.Maximized;
                playerWindow.Topmost = false; // allow minimizing / alt-tabbing
            }

            // Create the controller window and pass the player reference
            var controllerWindow = new MainWindow
            {
                Title = "Video Controller",
                Width = 400,
                Height = 350,
                Player = playerWindow
            };

            playerWindow.Show();
            controllerWindow.Show();

            // Start background loop video if available (Videos/background.mp4)
            var baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
            var bgPath = Path.Combine(baseDir, "Videos", "background.mp4");
            if (File.Exists(bgPath))
            {
                playerWindow.PlayBackgroundLoop(bgPath);
            }
        }
    }

}
