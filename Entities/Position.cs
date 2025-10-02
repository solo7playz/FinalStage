using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Зарплата не может быть отрицательной")]
        /// <summary>
        /// summary is not defined
        /// </summary>
        public double Salary { get; set; }

        #region Navigation
        public List<Employee> Employees { get; set; }
        #endregion
    }
}
