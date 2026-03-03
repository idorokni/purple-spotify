using Aurora.Client.WpfApplication.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.ViewModel
{
    internal class MediaPlayerViewModel : ObservableObject
    {
        public static MediaPlayerViewModel Instance { get; set; }
        private object _currentView;
        public string SearchQuery { get; set; }
        public RelayCommand SerchSongs { get; set; }
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public MediaPlayerViewModel()
        {
            Instance = this;
            CurrentView = new ChooseStationViewModel();
            SerchSongs = new RelayCommand(o =>
            {
                if (CurrentView is IDisposable disposable)
                {
                    disposable.Dispose();
                }
                CurrentView = new ChooseSongViewModel(null, null, Directory.GetFiles("C:\\Users\\Public\\Music", "*" + SearchQuery + "*.wav", SearchOption.AllDirectories).ToList());
            });
        }
    }
}
