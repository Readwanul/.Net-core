using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;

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
        public string create(Person person)
        {
            int result = personService.Create(person);
            if (result == 1)
            {
                return "Inserted Successfully.";
            }
            else
            {
                return result.ToString();
            }
        }

        [HttpGet("FindbyId/{Id}")]
        public Person FindbyId(int Id)
        {
            return personService.findbyId(Id);
        }
    }
}
