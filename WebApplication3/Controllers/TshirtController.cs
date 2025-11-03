using BusinessLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Models;
using DataAcessLayer.ApplicationContext;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TshirtController : ControllerBase
    {
        private readonly ITshirts tshirts;

        public TshirtController(ITshirts tshirts)
        {
            this.tshirts = tshirts;
        }


        [HttpGet("GetTShirts")]
        public ActionResult<List<Tshirt>> GetTshirts(int id = 0)
        {
            var result = this.tshirts.GetTshirts(id);
            return Ok(result);
        }


        [HttpPost("AddTShirt")]
        public IActionResult Addtshirt([FromBody] Tshirt tshirt)
        {
            this.tshirts.AddTshirt(tshirt);
            return Ok("TShirt added successfully.");
        }

        [HttpPut("UpdateTShirt")]
        public IActionResult UpdateTshirt([FromBody] Tshirt tshirt)
        {
            this.tshirts.UpdateTshirt(tshirt);
            return Ok("tshirt updated successfully.");
        }


        [HttpDelete("DeleteTShirt")]
        public IActionResult DeleteTshirt(int id)
        {
            this.tshirts.DeleteTshirt(id);
            return Ok("tshirt deleted successfully.");
        }



    }
}
