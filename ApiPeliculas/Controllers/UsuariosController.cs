//using ApiPeliculas.Modelos;
//using ApiPeliculas.Modelos.Dtos.CategoriaDtos;
//using ApiPeliculas.Modelos.Dtos.UsuarioDtos;
//using ApiPeliculas.Repositorio.IRepositorio;
//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System.Net;

//namespace ApiPeliculas.Controllers
//{
//    //[Route("api/[controller]")]
//    [Route("api/usuarios")]
//    [ApiController]
//    public class UsuariosController : ControllerBase
//    {
//        protected RespuestaAPI _respuestaApi;

//        private readonly IUsuarioRepositorio _usrepo;
//        private readonly IMapper _mapper;

//        // Constructor
//        public UsuariosController(IUsuarioRepositorio usrepo, IMapper mapper)
//        {
//            _usrepo = usrepo;
//            _mapper = mapper;
//            this._respuestaApi = new();
//        }


//        [HttpGet]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status403Forbidden)]
//        public IActionResult GetUsuarios()
//        {
//            var listaUsuarios = _usrepo.GetUsuarios();
//            var listaUsuariosDto = new List<UsuarioDto>();

//            foreach (var lista in listaUsuarios)
//            {
//                listaUsuariosDto.Add(_mapper.Map<UsuarioDto>(lista));
//            }

//            return Ok(listaUsuariosDto);
//        }


//        [HttpGet("{usuarioId:int}", Name = "GetUsuario")]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status403Forbidden)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public IActionResult GetUsuario(int usuarioId)
//        {
//            var itemUsuario = _usrepo.GetUsuario(usuarioId);
//            if (itemUsuario == null)
//            {
//                return NotFound();
//            }
//            var itemUsuarioDto = _mapper.Map<UsuarioDto>(itemUsuario);
//            return Ok(itemUsuarioDto);
//        }


//        [HttpPost("registro")]
//        [ProducesResponseType(StatusCodes.Status201Created)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<IActionResult> Registro([FromBody] UsuarioRegistroDto usuarioRegistroDto)
//        {
//            bool validarNombreUsuarioUnico = _usrepo.IsUniqueUser(usuarioRegistroDto.NombreUsuario);
//            if (!validarNombreUsuarioUnico)
//            {
//                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
//                _respuestaApi.IsSuccess = false;
//                _respuestaApi.ErrorMessages.Add("El nombre de usuario ya existe");
//                return BadRequest(_respuestaApi);
//            }

//            var usuario = await _usrepo.Registro(usuarioRegistroDto);
//            if (usuario == null)
//            {
//                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
//                _respuestaApi.IsSuccess = false;
//                _respuestaApi.ErrorMessages.Add("Error en el registro");
//                return BadRequest(_respuestaApi);
//            }

//            _respuestaApi.StatusCode = HttpStatusCode.OK;
//            _respuestaApi.IsSuccess = true;
//            return Ok(_respuestaApi);
//        }

//        [HttpPost("login")]
//        [ProducesResponseType(StatusCodes.Status201Created)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<IActionResult> Login([FromBody] UsuarioLoginDto usuarioLoginDto)
//        {

//            var respuestaLogin = await _usrepo.Login(usuarioLoginDto);

//            if (respuestaLogin.Usuario == null || string.IsNullOrEmpty(respuestaLogin.Token))
//            {
//                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
//                _respuestaApi.IsSuccess = false;
//                _respuestaApi.ErrorMessages.Add("El nombre de usuario o password son incorrectos");
//                return BadRequest(_respuestaApi);
//            }

//            _respuestaApi.StatusCode = HttpStatusCode.OK;
//            _respuestaApi.IsSuccess = true;
//            _respuestaApi.Result = respuestaLogin;
//            return Ok(_respuestaApi);
//        }

//    }
//}


using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos.UsuarioDtos;
using ApiPeliculas.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiPeliculas.Controllers
{
    [Route("api/usuarios")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usRepo;
        protected RespuestaAPI _respuestaApi;
        private readonly IMapper _mapper;

        public UsuariosController(IUsuarioRepositorio usRepo, IMapper mapper)
        {
            _usRepo = usRepo;
            _mapper = mapper;
            this._respuestaApi = new();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUsuarios()
        {
            var listaUsuarios = _usRepo.GetUsuarios();

            var listaUsuariosDto = new List<UsuarioDto>();

            foreach (var lista in listaUsuarios)
            {
                listaUsuariosDto.Add(_mapper.Map<UsuarioDto>(lista));
            }
            return Ok(listaUsuariosDto);
        }

        [HttpGet("{usuarioId:int}", Name = "GetUsuario")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetUsuario(int usuarioId)
        {
            var itemUsuario = _usRepo.GetUsuario(usuarioId);

            if (itemUsuario == null)
            {
                return NotFound();
            }

            var itemUsuarioDto = _mapper.Map<UsuarioDto>(itemUsuario);

            return Ok(itemUsuarioDto);
        }

        [HttpPost("registro")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Registro([FromBody] UsuarioRegistroDto usuarioRegistroDto)
        {
            bool validarNombreUsuarioUnico = _usRepo.IsUniqueUser(usuarioRegistroDto.NombreUsuario);
            if (!validarNombreUsuarioUnico)
            {
                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
                _respuestaApi.IsSuccess = false;
                _respuestaApi.ErrorMessages.Add("El nombre de usuario ya existe");
                return BadRequest(_respuestaApi);
            }

            var usuario = await _usRepo.Registro(usuarioRegistroDto);
            if (usuario == null)
            {
                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
                _respuestaApi.IsSuccess = false;
                _respuestaApi.ErrorMessages.Add("Error en el registro");
                return BadRequest(_respuestaApi);
            }

            _respuestaApi.StatusCode = HttpStatusCode.OK;
            _respuestaApi.IsSuccess = true;
            return Ok(_respuestaApi);

        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDto usuarioLoginDto)
        {

            var respuestaLogin = await _usRepo.Login(usuarioLoginDto);

            if (respuestaLogin.Usuario == null || string.IsNullOrEmpty(respuestaLogin.Token))
            {
                _respuestaApi.StatusCode = HttpStatusCode.BadRequest;
                _respuestaApi.IsSuccess = false;
                _respuestaApi.ErrorMessages.Add("El nombre de usuario o password son incorrectos");
                return BadRequest(_respuestaApi);
            }

            _respuestaApi.StatusCode = HttpStatusCode.OK;
            _respuestaApi.IsSuccess = true;
            _respuestaApi.Result = respuestaLogin;
            return Ok(_respuestaApi);
        }
    }
}

