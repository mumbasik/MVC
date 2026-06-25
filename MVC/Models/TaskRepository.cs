namespace MVC.Models
{
    public class TaskRepository
    {
        public static List<TodoTask> Tasks { get; set; } = new()
        {
            new TodoTask { Id = 1, Title = "Buy new laptop", Description = "Buy a new laptop for work", IsCompleted = false, CreatedAt = DateTime.Now.AddHours(-3) },
            new TodoTask { Id = 2, Title = "Upload a resume", Description = "Upload  updated resume to the job portal", IsCompleted = true, CreatedAt = DateTime.Now.AddHours(-5) },
            new TodoTask { Id = 3, Title = "Submit lab work", Description = "Send the project repository to the instructor", IsCompleted = false, CreatedAt = DateTime.Now.AddDays(-1) }
        };
    }
}
