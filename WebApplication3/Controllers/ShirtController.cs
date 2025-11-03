using BusinessLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Models;
using DataAcessLayer.ApplicationContext;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShirtController : ControllerBase
    {
        private readonly IShirts shirts;

        public ShirtController(IShirts shirts)
        {
            this.shirts = shirts;
        }


        [HttpGet("GetShirts")]
        public ActionResult<List<Shirt>> GetShirts(int id = 0)
        {
            var result = this.shirts.GetShirts(id);
            return Ok(result);
        }


        [HttpPost("AddShirt")]
        public IActionResult Addshirt([FromBody] Shirt shirt)
        {
            this.shirts.AddShirt(shirt);
            return Ok("Shirt added successfully.");
        }

        [HttpPut("UpdateShirt")]
        public IActionResult UpdateUser([FromBody] Shirt shirt)
        {
            this.shirts.UpdateShirt(shirt);
            return Ok("shirt updated successfully.");
        }


        [HttpDelete("DeleteShirt")]
        public IActionResult DeleteUser(int id)
        {
            this.shirts.DeleteShirt(id);
            return Ok("shirt deleted successfully.");
        }



    }
}
