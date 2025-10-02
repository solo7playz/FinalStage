using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public int OrderId { get; set; }

        #region Navigations
        public List<Ingridient> Ingridients { get; set; }
        public Order Order { get; set; }
        #endregion
    }
}
