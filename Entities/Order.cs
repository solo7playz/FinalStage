using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public double TotalPrice { get; set; }
        /// <summary>
        /// summer
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// tableId?
        /// </summary>
        public int TableId { get; set; }

        #region Navigations
        public Employee Employee { get; set; }
        public Table Table { get; set; }
        public List<Dish> Dishes { get; set; }
        #endregion
    }
}
