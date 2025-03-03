using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Modelos.Dtos.UsuarioDtos
{
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage = "El nombre de usuario es necesario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El password de usuario es necesario")]
        public string Password { get; set; }
    }
}
