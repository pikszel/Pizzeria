using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pizzeria.Models;
using System.Linq;

namespace Pizzeria.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        public PizzeriaContext _context = new PizzeriaContext();

        [HttpGet("allCategoriesWithPizzas")]
        public object GetAllCategoriesWithPizzas()
        {
            var result = _context.Categories
                .Include(c => c.Pizzas)
                .ToList();

            return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
        }

        [HttpGet("allPizzasWithCategory")]
        public object GetAllPizzasWithCategory()
        {
            var result = _context.Pizzas
                .Join(
                    _context.Categories,
                    pizza => pizza.CategoryId,
                    category => category.Id,
                    (pizza, category) => new
                    {
                        pizza.Id,
                        pizza.Name,
                        pizza.Price,
                        pizza.SizeCm,
                        pizza.PrepMinutes,
                        CategoryName = category.Name
                    })
                .ToList();

            return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
        }

        [HttpGet("pizzasOfCategory")]
        public object GetPizzasOfCategory([FromQuery] Guid categoryId)
        {
            var category = _context.Categories
                .Include(c => c.Pizzas)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    Pizzas = c.Pizzas.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        p.SizeCm,
                        p.PrepMinutes
                    }).ToList()
                })
                .Where(c => c.Id == categoryId)
                .FirstOrDefault();

            if (category == null)
            {
                return StatusCode(404, new { message = "Nincs ilyen kategória ID." });
            }

            return StatusCode(200, new { message = "Sikeres lekérdezés.", result = category });
        }

        [HttpGet("pizzaCountByCategory")]
        public object GetPizzaCountByCategory()
        {
            var result = _context.Categories
                .Select(c => new
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    PizzaCount = c.Pizzas.Count()
                })
                .OrderByDescending(x => x.PizzaCount)
                .ToList();

            return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
        }
    }
}
