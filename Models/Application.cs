namespace JobPortalSystem.Models
{
    public class Application
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int JobId { get; set; }
        public string ResumePath { get; set; }

        public User User { get; set; }
        public Job Job { get; set; }
    }
}