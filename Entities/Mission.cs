namespace Todoo_List.Entities
{
    public class Mission
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime Deadline { get; set; }

        public DateTime? FinishedAt { get; set; }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
            FinishedAt = DateTime.Now;
        }

        public void MarkAsNotCompleted()
        {
            IsCompleted = false;
            FinishedAt = null;
        }

        public int UserId { get; set; } 
        public User User { get; set; }  
    }

}
