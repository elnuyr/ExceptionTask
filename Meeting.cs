using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionsTask
{
    public class Meeting
    {
        public string  FullName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public Meeting(string fullname , DateTime fromdate , DateTime todate)
        {
            FullName = fullname;
            FromDate = fromdate;
            ToDate = todate;

            
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Fullname : {FullName} Fromdate : {FromDate} ToDate : {ToDate}");
        }
    }
     

}
