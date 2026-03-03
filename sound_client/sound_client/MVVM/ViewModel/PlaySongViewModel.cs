using Aurora.Client.WpfApplication.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace sound_client.MVVM.ViewModel
{
    public class PlaySongViewModel : ObservableObject, IDisposable
    {
        private readonly MediaPlayer _player;
        private readonly DispatcherTimer _timer;

        private string _songName;
        private string _singerName;

        private TimeSpan _currentTime;
        private TimeSpan _totalTime;

        private double _progress;
        private bool _isPlaying;

        public string SongName
        {
            get => _songName;
            set { _songName = value; OnPropertyChanged(); }
        }

        public string SingerName
        {
            get => _singerName;
            set { _singerName = value; OnPropertyChanged(); }
        }

        public string CurrentTimeText => _currentTime.ToString(@"mm\:ss");
        public string TotalTimeText => _totalTime.ToString(@"mm\:ss");

        public double Progress
        {
            get => _progress;
            set { _progress = value; OnPropertyChanged(); }
        }

        public bool IsPlaying
        {
            get => _isPlaying;
            set { _isPlaying = value; OnPropertyChanged(); }
        }

        public RelayCommand PlayCommand { get; set; }
        public RelayCommand FastForward { get; set; }
        public RelayCommand FastBackward { get; set; }

        public PlaySongViewModel(string stationName, string singerName, string songName)
        {
            SingerName = singerName;
            SongName = songName;

            _player = new MediaPlayer();
            _player.Volume = 1.0;
            _player.Position = TimeSpan.Zero;
            _player.Open(new Uri("C:\\Users\\Public\\Music\\" + stationName + "\\" + singerName + "\\" + songName + ".wav", UriKind.Absolute));

            _player.MediaOpened += (s, e) =>
            {
                if (_player.NaturalDuration.HasTimeSpan)
                {
                    _totalTime = _player.NaturalDuration.TimeSpan;
                    OnPropertyChanged(nameof(TotalTimeText));
                }
            };

            _player.MediaEnded += (s, e) =>
            {
                _timer.Stop();
                IsPlaying = false;
                _player.Position = TimeSpan.Zero;
                Progress = 0;
            };

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };

            _timer.Tick += Timer_Tick;
            PlayCommand = new RelayCommand(o =>
            {
                if (!IsPlaying)
                {
                    _player.Play();
                    _timer.Start();
                    IsPlaying = true;
                }
                else
                {
                    _player.Pause();
                    _timer.Stop();
                    IsPlaying = false;
                }
            });
            FastForward = new RelayCommand(o =>
            {
                if (_player.NaturalDuration.HasTimeSpan)
                {
                    _player.Position += TimeSpan.FromSeconds(5);
                    Timer_Tick(null, null);
                }
            });
            FastBackward = new RelayCommand(o =>
            {
                if (_player.NaturalDuration.HasTimeSpan)
                {
                    _player.Position -= TimeSpan.FromSeconds(5);
                    Timer_Tick(null, null);
                }
            });
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Tick -= Timer_Tick;

            _player.Stop();
            _player.Close();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_player.NaturalDuration.HasTimeSpan)
            {
                _currentTime = _player.Position;
                OnPropertyChanged(nameof(CurrentTimeText));

                if (_totalTime.TotalSeconds > 0)
                {
                    Progress = (_currentTime.TotalSeconds / _totalTime.TotalSeconds) * 100;
                }
            }
        }
    }
}
