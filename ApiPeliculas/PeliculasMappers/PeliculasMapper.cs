using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos.CategoriaDtos;
using ApiPeliculas.Modelos.Dtos.PeliculaDtos;
using ApiPeliculas.Modelos.Dtos.UsuarioDtos;
using AutoMapper;

namespace ApiPeliculas.PeliculasMapper
{
    public class PeliculasMapper : Profile
    {
        public PeliculasMapper()
        {
            CreateMap<Categoria, CategoriaDto>().ReverseMap();
            CreateMap<Categoria, CrearCategoriaDto>().ReverseMap();

            CreateMap<Pelicula, PeliculaDto>().ReverseMap();
            CreateMap<Pelicula, CrearPeliculaDto>().ReverseMap();

            CreateMap<Usuario, UsuarioDto>().ReverseMap();

            CreateMap<AppUsuario, UsuarioDatosDto>();
            CreateMap<AppUsuario, UsuarioDto>().ReverseMap();
        }
    }
}
