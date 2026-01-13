using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPWebApi_introduktion.Properties.Controllers
{
    //URLen för att routa hit kommer att se ut så här:
    //http://localhost:5122/api/student
    [Route("api/[controller]")]
    [ApiController]

    //En controller ärver från en basklass som heter ControllerBase
    //möjlighet att skapa upp metoder som kan kommunicera via http
    public class StudentController : ControllerBase
    {
        //en metod i ett web api kallas för en endpoint. IActionResult innebär
        //att det går att skicka data via http. dennna metoden tar emot ett get anrop
        [HttpGet]
        public IActionResult SayHello()
        {
            return Ok("Hello world!");
        }
    }
}
