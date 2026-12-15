using Microsoft.AspNetCore.Mvc;
using Pizzeria.Models;
using Pizzeria.Models.DTOs;
namespace Pizzeria.Controllers
{
    [Route("pizzas")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        public PizzeriaContext _context = new PizzeriaContext();

        [HttpPost("newPizza")]
        public object NewPizza(NewPizzaDTO newPizza)
        {
            var pizza = new Pizza()
            {
                Name = newPizza.Name,
                Price = newPizza.Price,
                SizeCm = newPizza.SizeCm,
                PrepMinutes = newPizza.PrepMinutes,
                CategoryId = newPizza.CategoryId
            };
            _context.Pizzas.Add(pizza);
            _context.SaveChanges();
            return StatusCode(201, new { message = "Új pizza sikeresen hozzáadva :)", result = pizza });
        }

        [HttpGet("allPizza")]
        public object GetAll()
        {
            var pizzas = _context.Pizzas.ToList();

            if (pizzas != null)
            {
                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = pizzas });
            }
            else if (pizzas!.Count == 0)
            {
                return StatusCode(404, new { message = "Nincs találat." });
            }
            else
            {
                return StatusCode(400, new { message = "Hiba a lekérdezésben." });
            }
        }

        [HttpGet("byId")]
        public object GetById([FromQuery] Guid id)
        {
            var pizzas = _context.Pizzas.FirstOrDefault(p => p.Id == id);
            if (pizzas != null)
            {
                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = pizzas });
            }
            else
            {
                return StatusCode(404, new { message = "Nincs ilyen ID." });
            }
        }
    }
}
