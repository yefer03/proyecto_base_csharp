using Microsoft.AspNetCore.Identity;

namespace ApiPeliculas.Modelos
{
    public class AppUsuario : IdentityUser
    {
        // Se pueden agregar los campos que sean necesarios 
        public string Nombre { get; set; }
    }
}
