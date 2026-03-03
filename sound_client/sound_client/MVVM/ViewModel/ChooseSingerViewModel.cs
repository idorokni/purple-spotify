using Aurora.Client.WpfApplication.Core;
using sound_client.MVVM.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.ViewModel
{
    public class ChooseSingerViewModel : ObservableObject
    {
        private string _stationName;
        public ObservableCollection<SingerModel> Singers { get; set; } = new ObservableCollection<SingerModel>();
        public string StationName
        {
            get { return _stationName; }
            set
            {
                _stationName = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand SelectSingerCommand { get; set; }
        public ChooseSingerViewModel(StationModel station)
        {
            StationName = station.StationName;
            SelectSingerCommand = new RelayCommand(o =>
            {
                var singer = o as SingerModel;
                if (singer != null)
                {
                    MediaPlayerViewModel.Instance.CurrentView = new ChooseSongViewModel(station.StationName, singer.SingerName);
                }
            });
            Directory.GetDirectories("C:\\Users\\Public\\Music\\" + StationName)
            .ToList()
            .ForEach(station_name =>
            {
                Singers.Add(new SingerModel()
                {
                    SingerName = station_name.Split('\\').Last(),
                    SelectSingerCommand = SelectSingerCommand
                });
            });

        }
    }
}
