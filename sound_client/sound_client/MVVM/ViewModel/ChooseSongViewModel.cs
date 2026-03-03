using Aurora.Client.WpfApplication.Core;
using sound_client.MVVM.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.ViewModel
{
    public class ChooseSongViewModel : ObservableObject
    {
        private string _singerName;
        public string SingerName { get { return _singerName; } set { _singerName = value; OnPropertyChanged(); } }
        public ObservableCollection<SongModel> Songs { get; set; } = new ObservableCollection<SongModel>();
        public RelayCommand SelectSongCommand { get; set; }
        public ChooseSongViewModel(string stationName, string singerName, List<string> searchFiles = null)
        {
            SingerName = singerName;
            SelectSongCommand = new RelayCommand(o =>
            {
                if (o is SongModel)
                {
                    var song = o as SongModel;
                    MediaPlayerViewModel.Instance.CurrentView = new PlaySongViewModel(song.SongStation, song.SongSinger, song.SongName);
                }
            });
            if(searchFiles != null)
            {
                searchFiles.ForEach(song_name =>
                {
                    Songs.Add(new SongModel()
                    {
                        SongStation = song_name.Split('\\').ElementAt(song_name.Split('\\').Length - 3),
                        SongSinger = song_name.Split('\\').ElementAt(song_name.Split('\\').Length - 2),
                        SongName = song_name.Split('\\').Last().Split('.').First(),
                        SelectSongCommand = SelectSongCommand,
                    });
                });
                return;
            }
            Directory.GetFiles("C:\\Users\\Public\\Music\\" + stationName + "\\" + singerName)
                .ToList()
                .ForEach(song_name =>
                {
                    Songs.Add(new SongModel()
                    {
                        SongName = song_name.Split('\\').Last().Split('.').First(),
                        SongSinger = singerName,
                        SongStation = stationName,
                        SelectSongCommand = SelectSongCommand,
                    });
                });
        }
    }
}
