using ASP_Hw_14._0.Data;
using ASP_Hw_14._0.DTO;
using ASP_Hw_14._0.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ASP_Hw_14._0.Controllers
{
    namespace MyCarShop.Controllers
    {
        [ApiController]
        [Route("api/cars")]
        public class CarsController : ControllerBase
        {
            // Получаем пользователя из токена
            private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            [Authorize]
            [HttpGet]
            public IActionResult GetCars()
            {
                return Ok(AppDbContext.Cars);
            }

            [Authorize]
            [HttpPost]
            public IActionResult AddCar(CarDto dto)
            {
                var car = new Car
                {
                    Id = Guid.NewGuid(),
                    Brand = dto.Brand,
                    Model = dto.Model,
                    Price = dto.Price,
                    OwnerId = GetUserId()
                };
                AppDbContext.Cars.Add(car);
                return Ok(car);
            }

            [Authorize]
            [HttpDelete("{id}")]
            public IActionResult DeleteCar(Guid id)
            {
                var car = AppDbContext.Cars.FirstOrDefault(c => c.Id == id && c.OwnerId == GetUserId());
                if (car == null) return NotFound();
                AppDbContext.Cars.Remove(car);
                return NoContent();
            }
        }
    }
}
