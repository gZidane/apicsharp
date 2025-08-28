using System.ComponentModel.DataAnnotations.Schema;

namespace api1.Models
{
    public class Post
    {
        public int id { get; set; }

        [Column("id_usuario")]
        public int idUsuario { get; set; }
        public string texto { get; set; }

        public string fecha { get; set; }

        public Usuario usuario { get; set; }
    }
}