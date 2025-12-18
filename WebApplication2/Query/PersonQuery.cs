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
        public int CreatePerson(Person person)
        {
            try
            {
                _db.Persons.Add(person);
                int issaved =_db.SaveChanges();

                return issaved;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public Person findbyId(int id)
        {
            Person? P=_db.Persons.Find(id);
            return P;
            
        }
        public bool DeletePerson(int id)
        {
            Person? P = _db.Persons.Find(id);
            if (P != null)
            {
                _db.Persons.Remove(P);
                _db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
