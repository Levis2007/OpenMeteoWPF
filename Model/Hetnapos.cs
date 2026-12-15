using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Model
{
    public class Hetnapos
    {
        public Hourly hourly { get; set; }
        public CurrentWeather current { get; set; }

        public Hetnapos(Hourly hourly)
        {
            this.hourly = hourly;
        }
    }

    public class Hourly 
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<double> precipitation { get; set; }
    }

    public class CurrentWeather
    {
        public string time { get; set; }
        public double temperature_2m { get; set; }
        public double precipitation { get; set; }
    }
}
