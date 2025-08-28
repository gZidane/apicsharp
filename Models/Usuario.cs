using System.Collections.Generic;

namespace api1.Models
{
    public class Usuario
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string correo { get; set; }

        public string password { get; set; }


        // Referencia a que un usuario tiene muchos post
        public ICollection<Post> posts { get; set; }
    }
}
