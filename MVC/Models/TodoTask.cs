using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class TodoTask
    {
      
            public int Id { get; set; }

            
            public string Title { get; set; } 

           
            public string Description { get; set; } 

           
            public bool IsCompleted { get; set; } = false;

          
            public DateTime CreatedAt { get; set; } = DateTime.Now;
        
    }
}
