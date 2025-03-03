//using ApiPeliculas.Data;
//using ApiPeliculas.Modelos;
//using ApiPeliculas.Modelos.Dtos.UsuarioDtos;
//using ApiPeliculas.Repositorio.IRepositorio;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using XSystem.Security.Cryptography;

//namespace ApiPeliculas.Repositorio
//{
//    public class UsuarioRepositorio : IUsuarioRepositorio
//    {
//        public readonly ApplicationDbContext _bd;

//        private string claveSecreta;

//        public UsuarioRepositorio(ApplicationDbContext bd, IConfiguration config)
//        {
//            _bd = bd;
//            claveSecreta = config.GetValue<string>("ApiSettings:Secreta");
//        }

//        public Usuario GetUsuario(int usuarioId)
//        {
//            return _bd.Usuario.FirstOrDefault(c => c.Id == usuarioId);

//        }

//        public ICollection<Usuario> GetUsuarios()
//        {
//            return _bd.Usuario.OrderBy(c => c.Nombre).ToList();
//        }

//        public bool IsUniqueUser(string usuario)
//        {
//            var usuarioBd = _bd.Usuario.FirstOrDefault(c => c.NombreUsuario == usuario);
//            if (usuario == null)
//            {
//                return true;
//            }
//            return false;
//        }

//        public async Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto)
//        {
//            var passwordEncriptado = obtenermd5(usuarioLoginDto.Password);

//            var usuario = _bd.Usuario.FirstOrDefault(
//                u => u.NombreUsuario.ToLower() == usuarioLoginDto.NombreUsuario.ToLower()
//                && u.Password == passwordEncriptado
//                );

//            //Validamos si el usuario no existe con la combinación de usuario y contraseña correcta
//            if (usuario == null)
//            {
//                return new UsuarioLoginRespuestaDto()
//                {
//                    Token = "",
//                    Usuario = null
//                };
//            }

//            //Aquí existe el usuario entonces podemos procesar el login
//            var manejadoToken = new JwtSecurityTokenHandler();
//            var key = Encoding.ASCII.GetBytes(claveSecreta);

//            var tokenDescriptor = new SecurityTokenDescriptor
//            {
//                Subject = new ClaimsIdentity(new Claim[]
//                {
//                    new Claim(ClaimTypes.Name, usuario.NombreUsuario.ToString()),
//                    new Claim(ClaimTypes.Role, usuario.Role)
//                }),
//                Expires = DateTime.UtcNow.AddDays(7),
//                SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
//            };

//            var token = manejadoToken.CreateToken(tokenDescriptor);

//            UsuarioLoginRespuestaDto usuarioLoginRespuestaDto = new UsuarioLoginRespuestaDto()
//            {
//                Token = manejadoToken.WriteToken(token),
//                Usuario = usuario
//            };

//            return usuarioLoginRespuestaDto;
//        }

//        public async Task<Usuario> Registro(UsuarioRegistroDto usuarioRegistroDto)
//        {
//            var paswordEncriptado = obtenermd5(usuarioRegistroDto.Password);
//            Usuario usuario = new Usuario
//            {
//                NombreUsuario = usuarioRegistroDto.NombreUsuario,
//                Nombre = usuarioRegistroDto.Nombre,
//                Password = paswordEncriptado,
//                Role = usuarioRegistroDto.Role
//            };

//            _bd.Usuario.Add(usuario);
//            await _bd.SaveChangesAsync();
//            usuario.Password = paswordEncriptado;
//            return usuario;
//        }


//        //Método para encriptar contraseña con MD5 se usa tanto en el Acceso como en el Registro
//        public static string obtenermd5(string valor)
//        {
//            MD5CryptoServiceProvider x = new MD5CryptoServiceProvider();
//            byte[] data = System.Text.Encoding.UTF8.GetBytes(valor);
//            data = x.ComputeHash(data);
//            string resp = "";
//            for (int i = 0; i < data.Length; i++)
//                resp += data[i].ToString("x2").ToLower();
//            return resp;
//        }
//    }
//}


using ApiPeliculas.Data;
using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos;
using ApiPeliculas.Modelos.Dtos.UsuarioDtos;
using ApiPeliculas.Repositorio.IRepositorio;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using XSystem.Security.Cryptography;

namespace ApiPeliculas.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ApplicationDbContext _bd;
        private string claveSecreta;

        public UsuarioRepositorio(ApplicationDbContext bd, IConfiguration config)
        {
            _bd = bd;
            claveSecreta = config.GetValue<string>("ApiSettings:Secreta");
        }

        public Usuario GetUsuario(int usuarioId)
        {
            return _bd.Usuario.FirstOrDefault(c => c.Id == usuarioId);
        }

        public ICollection<Usuario> GetUsuarios()
        {
            return _bd.Usuario.OrderBy(c => c.NombreUsuario).ToList();
        }

        public bool IsUniqueUser(string usuario)
        {
            var usuarioBd = _bd.Usuario.FirstOrDefault(u => u.NombreUsuario == usuario);
            if (usuarioBd == null)
            {
                return true;
            }
            return false;
        }

        public async Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto)
        {
            var passwordEncriptado = obtenermd5(usuarioLoginDto.Password);

            var usuario = _bd.Usuario.FirstOrDefault(
                u => u.NombreUsuario.ToLower() == usuarioLoginDto.NombreUsuario.ToLower()
                && u.Password == passwordEncriptado
                );

            //Validamos si el usuario no existe con la combinación de usuario y contraseña correcta
            if (usuario == null)
            {
                return new UsuarioLoginRespuestaDto()
                {
                    Token = "",
                    Usuario = null
                };
            }

            //Aquí existe el usuario entonces podemos procesar el login
            var manejadoToken = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(claveSecreta);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario.ToString()),
                    new Claim(ClaimTypes.Role, usuario.Role)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = manejadoToken.CreateToken(tokenDescriptor);

            UsuarioLoginRespuestaDto usuarioLoginRespuestaDto = new UsuarioLoginRespuestaDto()
            {
                Token = manejadoToken.WriteToken(token),
                Usuario = usuario
            };

            return usuarioLoginRespuestaDto;
        }

        public async Task<Usuario> Registro(UsuarioRegistroDto usuarioRegistroDto)
        {
            var passwordEncriptado = obtenermd5(usuarioRegistroDto.Password);

            Usuario usuario = new Usuario()
            {
                NombreUsuario = usuarioRegistroDto.NombreUsuario,
                Password = passwordEncriptado,
                Nombre = usuarioRegistroDto.Nombre,
                Role = usuarioRegistroDto.Role
            };

            _bd.Usuario.Add(usuario);
            await _bd.SaveChangesAsync();
            usuario.Password = passwordEncriptado;
            return usuario;
        }

        //Método para encriptar contraseña con MD5 se usa tanto en el Acceso como en el Registro
        public static string obtenermd5(string valor)
        {
            MD5CryptoServiceProvider x = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.UTF8.GetBytes(valor);
            data = x.ComputeHash(data);
            string resp = "";
            for (int i = 0; i < data.Length; i++)
                resp += data[i].ToString("x2").ToLower();
            return resp;
        }
    }
}
