using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    /// <summary>
    /// ingr entity
    /// </summary>
    public class Ingridient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit {  get; set; }
        public double QuantityInStock { get; set; }
        public int DishId { get; set; }

        #region Navigations
        public Dish Dish { get; set; }
        #endregion
    }
}
