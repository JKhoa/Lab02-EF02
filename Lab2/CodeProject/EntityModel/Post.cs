using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel
{
    [Table("Post")]
    public class Post
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PostId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string Author { get; set; }

        public bool IsPublished { get; set; }

        [StringLength(500)]
        public string Summary { get; set; }

        [StringLength(255)]
        public string Tags { get; set; }

        // Foreign key
        [Required]
        public int BlogId { get; set; }

        // Navigation property
        [ForeignKey("BlogId")]
        public virtual Blog Blog { get; set; }

        public Post()
        {
            CreatedDate = DateTime.Now;
            IsPublished = false;
        }
    }
}
