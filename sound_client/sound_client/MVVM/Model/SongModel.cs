using Aurora.Client.WpfApplication.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.Model
{
    public class SongModel
    {
        public string SongName { get; set; }
        public string SongSinger { get; set; }
        public string SongStation { get; set; }
        public RelayCommand SelectSongCommand { get; set; }
    }
}
