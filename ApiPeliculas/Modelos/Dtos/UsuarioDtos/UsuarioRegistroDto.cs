using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Modelos.Dtos.UsuarioDtos
{
    public class UsuarioRegistroDto
    {
        [Required(ErrorMessage = "El nombre de usuario es necesario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es necesario")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El password de usuario es necesario")]
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
