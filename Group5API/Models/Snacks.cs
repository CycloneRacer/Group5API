namespace Group5API.Models
{
    public class Snacks
    {
        public int ID { get ; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string favSnack { get; set; }
        public string favSnack2 { get; set; }

        public Snacks() { }

        public Snacks(int id, string firstname, string lastname, string favsnack, string favsnack2)
        {
            ID = id;
            firstName = firstname;
            lastName = lastname;
            favSnack = favsnack;
            favSnack2 = favsnack2;
        } 

    }
}
