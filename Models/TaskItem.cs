namespace TaskManagementAPI.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public int Priority { get; set; } = 1;//1-Low, 2-Medium, 3-High
        public DateTime? DueDate { get; set; } 
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        //Foreign Key
        public int UserId { get; set; }
        //Navigation Property
        public User User { get; set; } = null!;
    }
}
