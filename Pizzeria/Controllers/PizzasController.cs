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
            // Ellenőrizzük, hogy létezik-e a megadott kategória
            var categoryExists = _context.Categories.Any(c => c.Id == newPizza.CategoryId);
            if (!categoryExists)
            {
                return StatusCode(404, new { message = "A megadott kategória nem található." });
            }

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

        [HttpPut("updatePizza")]
        public object UpdatePizza([FromQuery] Guid id, UpdatePizzaDTO updatePizza)
        {
            var pizza = _context.Pizzas.FirstOrDefault(p => p.Id == id);
            if (pizza == null)
            {
                return StatusCode(404, new { message = "Nincs ilyen pizza ID." });
            }

            // Ellenőrizzük, hogy létezik-e az újként megadott kategória
            var categoryExists = _context.Categories.Any(c => c.Id == updatePizza.CategoryId);
            if (!categoryExists)
            {
                return StatusCode(404, new { message = "A megadott kategória nem található." });
            }

            pizza.Name = updatePizza.Name;
            pizza.Price = updatePizza.Price;
            pizza.SizeCm = updatePizza.SizeCm;
            pizza.PrepMinutes = updatePizza.PrepMinutes;
            pizza.CategoryId = updatePizza.CategoryId;
            _context.SaveChanges();
            return StatusCode(200, new { message = "Sikeres módosítás.", result = pizza });
        }

        [HttpDelete("deletePizza")]
        public object DeletePizza([FromQuery] Guid id)
        {
            var pizza = _context.Pizzas.Find(id);
            if (pizza != null)
            {
                _context.Pizzas.Remove(pizza);
                _context.SaveChanges();
                return StatusCode(200, new { message = "Pizza sikeresen törölve.", result = pizza });
            }
            else
            {
                return StatusCode(404, new { message = "Nincs ilyen ID." });
            }
        }
    }
}
