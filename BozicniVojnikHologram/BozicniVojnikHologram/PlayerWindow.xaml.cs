using System;
using System.Windows;
using System.Windows.Media;

namespace BozicniVojnikHologram
{
    /// <summary>
    /// Full-screen window responsible for playing video.
    /// </summary>
    public partial class PlayerWindow : Window
    {
        private string? _backgroundVideoPath;
        private bool _isPlayingBackground;

        public PlayerWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Start (or change) the looping background video.
        /// </summary>
        public void PlayBackgroundLoop(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            _backgroundVideoPath = filePath;
            _isPlayingBackground = true;
            InternalPlay(filePath);
        }

        /// <summary>
        /// Plays a single video once. When it finishes, the background loop (if set) will resume.
        /// </summary>
        public void PlayVideoOnce(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            _isPlayingBackground = false;
            InternalPlay(filePath);
        }

        private void InternalPlay(string filePath)
        {
            try
            {
                Player.Stop();
                Player.Source = new Uri(filePath, UriKind.Absolute);
                Player.Position = TimeSpan.Zero;
                Player.Play();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Could not play video:\n{ex.Message}", "Playback error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Player_MediaEnded(object sender, RoutedEventArgs e)
        {
            // If we were playing background, just loop it
            if (_isPlayingBackground && _backgroundVideoPath is not null)
            {
                InternalPlay(_backgroundVideoPath);
                return;
            }

            // We finished a one-shot video; resume background if available
            if (_backgroundVideoPath is not null)
            {
                _isPlayingBackground = true;
                InternalPlay(_backgroundVideoPath);
            }
        }
    }
}

