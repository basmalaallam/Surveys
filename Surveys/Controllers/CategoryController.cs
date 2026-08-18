using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public CategoryController()
        {
            
        }

        [HttpGet("GetCategories")]
        public ActionResult GetCategories()
        {
            return Ok("Ok");
        }
    }
}