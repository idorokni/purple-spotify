using Aurora.Client.WpfApplication.Core;
using sound_client.MVVM.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace sound_client.MVVM.ViewModel
{
    internal class ChooseStationViewModel : ObservableObject
    {
        public ObservableCollection<StationModel> Stations { get; set; } = new ObservableCollection<StationModel>();
        public RelayCommand SelectStationCommand { get; set; }
        public ChooseStationViewModel()
        {
            SelectStationCommand = new RelayCommand(o =>
            {
                var station = o as StationModel;
                if (station != null)
                {
                    MediaPlayerViewModel.Instance.CurrentView = new ChooseSingerViewModel(station);
                }
            });
            Directory.GetDirectories("C:\\Users\\Public\\Music")
                .ToList()
                .ForEach(station_name =>
                {
                    Stations.Add(new StationModel()
                    {
                        StationName = station_name.Split('\\').Last(),
                        SelectStationCommand = SelectStationCommand,
                    });
                });
        }
    }
}
