namespace Group5API.Models
{
    public class Hobbies
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Hobby { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        public Hobbies() { }

        public Hobbies(int id, string name, string hobby, string category, string description)
        {
            Id = id;
            Name = name;
            Hobby = hobby;
            Category = category;
            Description = description;
        }
    }
}