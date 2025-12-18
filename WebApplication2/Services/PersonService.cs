using WebApplication2.Models;
using WebApplication2.Query;

namespace WebApplication2.Services
{
    public class PersonService
    {
        private readonly PersonQuery personQuery;
        public PersonService(PersonQuery PQ) {
            personQuery = PQ;
        }
        public IEnumerable<Models.Person> GetAllPersons()
        {
            return personQuery.GetAllPersons();
        }

        public int Create(Person person)
        {
            return personQuery.CreatePerson(person);
        }
        public Person findbyId(int id)
        {
            return personQuery.findbyId(id);
        }
    }
}
