using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IoTPlatform.WorkerService.Models
{
    public class InfluxDbOptions
    {
        public string Url { get; set; } = "";
        public string Bucket { get; set; } = "";
        public string Org { get; set; } = "";
        public string Token { get; set; } = "";
    }
}
