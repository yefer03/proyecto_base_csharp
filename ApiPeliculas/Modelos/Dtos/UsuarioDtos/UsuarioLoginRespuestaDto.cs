namespace ApiPeliculas.Modelos.Dtos.UsuarioDtos
{
    public class UsuarioLoginRespuestaDto
    {
        public Usuario Usuario { get; set; }
        public string Role { get; set; }
        public string Token { get; set; }
    }
}
