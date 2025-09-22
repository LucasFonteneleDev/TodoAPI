using System.ComponentModel.DataAnnotations;

namespace TodoAPI.Entity.Base
{
    public class EntidadeBase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime data_cadastro {  get; set; }

        public DateTime data_update { get; set; }

    }
}
