using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IoTPlatform.WorkerService.Models
{
    public class MqttOptions
    {
        public string Broker { get; set; } = "";
        public int Port { get; set; } = 1883;
        public string[] Topics { get; set; } = Array.Empty<string>();
    }
}
