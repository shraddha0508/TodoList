namespace ToDolist.Model
{
    public class Todotask
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string? Discription { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = "Medium";
        public bool IsComplete { get; set; } = false;


    }
}
