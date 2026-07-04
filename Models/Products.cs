using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mini_store.Models
{
    public class Product
    {
        [Key]
        public int Id{get;set;}
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Images { get; set; }
       public int CategoryId { get; set; }
       
       [ForeignKey("CategoryId")]
       public virtual Categories Categories { get; set; }
     public virtual Image Image { get; set; }


    }
    }