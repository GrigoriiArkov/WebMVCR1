namespace WebMVCR1.Models
{
    public class PersonRepository
    {
        private List<Person> persons = new List<Person>();

        public int NumberOfPerson //возвращает колличество персон
        {
            get
            {
                return persons.Count();
            }
        }

        public IEnumerable<Person> GetAllResponses //возвращает коллекцию 
        {
            get
            {
                return persons;
            }
        }

        public void AddResponse (Person pers) //Добавляет персон
        {
            persons.Add(pers);
        }
    }
}
