using System.ComponentModel.DataAnnotations;
using TodoAPI.Entity.Base;

namespace TodoAPI.Entity
{
    public class Anotacao : EntidadeBase
    {
        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Texto { get; set; }
    }
}
