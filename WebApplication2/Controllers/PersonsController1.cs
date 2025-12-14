using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonsController1 : ControllerBase
    {
        private readonly Services.PersonService personService;
        public PersonsController1(Services.PersonService ps)
        {
            personService = ps;
        }


        [Route("GetAll")]
        [HttpGet]
        public IEnumerable<Models.Person> Get()
        {
            return personService.GetAllPersons().ToList();
        }

        [Route("CreatePerson")]
        [HttpPost]
        public IActionResult CreatePerson([FromBody] Models.Person person)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Logic to add the person to the database would go here
            return Ok("Person created successfully");
        }
    }
}
