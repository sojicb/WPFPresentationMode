using System;
using System.IO;
using System.Windows;

namespace BozicniVojnikHologram
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Reference to the full-screen player window.
        /// This is set from App.xaml.cs when the application starts.
        /// </summary>
        public PlayerWindow? Player { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void PlayVideo(string fileName)
        {
            if (Player == null)
            {
                System.Windows.MessageBox.Show("Player window is not available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Expect videos to be in a 'Videos' folder next to the executable.
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var videoPath = Path.Combine(baseDir, "Videos", fileName);

            if (!File.Exists(videoPath))
            {
				System.Windows.MessageBox.Show($"Video file not found:\n{videoPath}", "Missing file", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Player.PlayVideoOnce(videoPath);
        }

        private void PlayVideo1_Click(object sender, RoutedEventArgs e) => PlayVideo("video1.mp4");
        private void PlayVideo2_Click(object sender, RoutedEventArgs e) => PlayVideo("video2.mp4");
        private void PlayVideo3_Click(object sender, RoutedEventArgs e) => PlayVideo("video3.mp4");
        private void PlayVideo4_Click(object sender, RoutedEventArgs e) => PlayVideo("video4.mp4");
        private void PlayVideo5_Click(object sender, RoutedEventArgs e) => PlayVideo("video5.mp4");
        private void PlayVideo6_Click(object sender, RoutedEventArgs e) => PlayVideo("video6.mp4");
    }
}