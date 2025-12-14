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
    }
}
