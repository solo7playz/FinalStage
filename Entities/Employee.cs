using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public double CountOfHours { get; set; }
        public int PositionId { get; set; }
        public string Adress { get; set; }

        #region Navigations
        public Position Position { get; set; }
        public List<Order> Orders { get; set; }
        #endregion
    }
}
