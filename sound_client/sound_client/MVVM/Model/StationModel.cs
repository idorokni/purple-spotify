using Aurora.Client.WpfApplication.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.Model
{
    public class StationModel
    {
        public string StationName { get; set; }
        public RelayCommand SelectStationCommand { get; set; }
    }
}
