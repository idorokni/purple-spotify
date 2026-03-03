using Aurora.Client.WpfApplication.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sound_client.MVVM.Model
{
    public class SingerModel
    {
        public string SingerName { get; set; }
        public RelayCommand SelectSingerCommand { get; set; }
    }
}
