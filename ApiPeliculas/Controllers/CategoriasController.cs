using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos.CategoriaDtos;
using ApiPeliculas.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using XAct.Messages;

namespace ApiPeliculas.Controllers
{
    //[Authorize]
    [Route("api/categorias")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        // Inyecta las dependencias
        private readonly ICategoriaRepositorio _ctrepo;
        private readonly IMapper _mapper;

        // Constructor
        public CategoriasController(ICategoriaRepositorio ctrepo, IMapper mapper)
        {
            _ctrepo = ctrepo;
            _mapper = mapper;
        }


        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetCategorias()
        {
            var listaCategorias = _ctrepo.GetCategorias();
            var listaCategoriasDTO = new List<CategoriaDto>();

            foreach (var lista in listaCategorias)
            {
                listaCategoriasDTO.Add(_mapper.Map<CategoriaDto>(lista));
            }

            return Ok(listaCategoriasDTO);
        }


        [AllowAnonymous]
        [HttpGet("{categoriaId:int}", Name = "GetCategoria")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]  
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCategoria(int categoriaId)
        {
            var itemCategoria = _ctrepo.GetCategoria(categoriaId);
            if (itemCategoria == null)
            {
                return NotFound();
            }
            var itemCategoriaDTO = _mapper.Map<CategoriaDto>(itemCategoria);
            return Ok(itemCategoriaDTO);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CrearCategoria([FromBody] CategoriaDto categoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (categoriaDto == null)
            {
                return BadRequest(ModelState);
            }

            if (_ctrepo.ExisteCategoria(categoriaDto.Nombre))
            {
                ModelState.AddModelError("", $"La categoría {categoriaDto.Nombre} ya existe");
                return StatusCode(404, ModelState);
            }

            var categoria = _mapper.Map<Categoria>(categoriaDto);

            if (!_ctrepo.CrearCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el registro {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetCategoria", new { categoriaId = categoria.Id }, categoria);
        }


        [Authorize(Roles = "Admin")]
        [HttpPatch("{categoriaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ActualizarPatchCategoria(int categoriaId, [FromBody] CategoriaDto categoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (categoriaDto == null || categoriaId != categoriaDto.Id)
            {
                return BadRequest(ModelState);
            }

            if (!_ctrepo.ExisteCategoria(categoriaId))
            {
                return NotFound($"No se encontró la categoria {categoriaDto.Nombre}");
            }

            var categoria = _mapper.Map<Categoria>(categoriaDto);

            if (!_ctrepo.ActualizarCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo salió mal al actualizar la categoría {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [Authorize(Roles = "Admin")]    
        [HttpDelete("{categoriaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult BorrarCategoria(int categoriaId)
        {
            if (!_ctrepo.ExisteCategoria(categoriaId))
            {
                return NotFound();
            }

            var categoria = _ctrepo.GetCategoria(categoriaId);

            if (!_ctrepo.BorrarCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo salió mal al eliminar la categoría {categoria.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }
}
