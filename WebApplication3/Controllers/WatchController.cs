using BusinessLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Models;
using DataAcessLayer.ApplicationContext;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WatchController : ControllerBase
    {
        private readonly IWatchs watchs;

        public WatchController(IWatchs watchs)
        {
            this.watchs = watchs;
        }


        [HttpGet("GetWatchs")]
        public ActionResult<List<Watch>> GetWatchs(int id = 0)
        {
            var result = this.watchs.GetWatchs(id);
            return Ok(result);
        }


        [HttpPost("AddWatch")]
        public IActionResult AddWatch([FromBody] Watch watch)
        {
            this.watchs.AddWatch(watch);
            return Ok("Watch added successfully.");
        }

        [HttpPut("UpdateWatch")]
        public IActionResult UpdateWatch([FromBody] Watch watch)
        {
            this.watchs.UpdateWatch(watch);
            return Ok("watch updated successfully.");
        }


        [HttpDelete("DeleteWatch")]
        public IActionResult DeleteWatch(int id)
        {
            this.watchs.DeleteWatch(id);
            return Ok("watch deleted successfully.");
        }



    }
}
