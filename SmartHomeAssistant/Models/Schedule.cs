using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAssistant.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public string TaskName { get; set; }
        public TimeSpan Time { get; set; }
        public string DaysOfWeek { get; set; }
        public string DeviceAction { get; set; }
    }
}
