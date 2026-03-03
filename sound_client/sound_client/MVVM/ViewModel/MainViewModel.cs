using Aurora.Client.WpfApplication.Core;
using sound_client.MVVM.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.ViewModel
{
    internal class MainViewModel : ObservableObject
    {
        public static MainViewModel Instance { get; private set; }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand EndProgramCommand { get; set; }
        public RelayCommand MinimizeProgramCommand { get; set; }
        public RelayCommand HomeCommand { get; set; }


        public MainViewModel()
        {
            Instance = this;
            EndProgramCommand = new RelayCommand(async o =>
            {
                await Task.Delay(500);
                Environment.Exit(0);
            });
            MinimizeProgramCommand = new RelayCommand(async o =>
            {
                await Task.Delay(500);
                App.Current.MainWindow.WindowState = System.Windows.WindowState.Minimized;
            });
            HomeCommand = new RelayCommand(async o =>
            {
                if ((CurrentView as MediaPlayerViewModel).CurrentView is PlaySongViewModel playSongViewModel)
                {
                    playSongViewModel.Dispose();
                }
                if (CurrentView is IDisposable disposable)
                {
                    disposable.Dispose();
                }
                CurrentView = new MediaPlayerViewModel();
            });
            CurrentView = new MediaPlayerViewModel();
        }
    }
}
