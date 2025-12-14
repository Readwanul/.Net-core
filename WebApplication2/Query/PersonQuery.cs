using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Query
{
    public class PersonQuery
    {
        DBclass _db;
        public PersonQuery(DBclass dBclass) {
            _db = dBclass;
        }

        public IEnumerable<Person> GetAllPersons()
        {
            return _db.Persons.ToList();
        }


    }
}
