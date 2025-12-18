using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskMVC.Models.Authintication;

namespace TaskMVC.Models
{
    public class AppTask
    {
        
        public int Id { get; set; }

        [MaxLength(10,ErrorMessage ="The Name shoud be less than 10 charecters")]
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime DeadTime { get; set; }
        public DateTime CreateAt { get; set; }


        [ForeignKey(nameof(TaskCategory))]
        public int TaskCategoryId { get; set; }
        public TaskCategory? taskCategory { get; set; }

        [ForeignKey(nameof(appUser))]
        public string AppUserId { get; set; }
        public AppUser? appUser { get; set; }
    }
}
