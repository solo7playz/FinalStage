using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Table
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int CountOfSeats { get; set; }
        public bool IsAvailable { get; set; }

        #region Navigations
        public Order Order { get; set; }
        #endregion
    }
}
