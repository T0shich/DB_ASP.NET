using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Dish
    {
        [Key]
        public int DishId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public ICollection<OrderDish> OrderDishes { get; set; } = new List<OrderDish>();
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }

        public int? EmployeeId { get; set; }

        public virtual Employee? Employee { get; set; }

        public ICollection<OrderDish> OrderDishes { get; set; } = new List<OrderDish>();
    }

    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Должность обязательна")]
        public string Position { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    public class OrderDish
    {
        [Key, Column(Order = 0)]
        public int OrderId { get; set; }

        [Key, Column(Order = 1)]
        public int DishId { get; set; }

        public int Quantity { get; set; }

        public virtual Order? Order { get; set; } 
        public virtual Dish? Dish { get; set; }
    }
}
