using Aplication.DTOs;
using AutoMapper;
using Domain.Entity;

namespace Aplication.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //mapeando el rol
            //crear rol
            CreateMap<Rol, RolDTO>().ReverseMap();
            //listar rol(id y nombre)
            CreateMap<Rol, ListarRolDTO>();
            //listar rol(id y nombre) los usuarios que pertenecen a ese rol
            CreateMap<Rol, RolDetalleDTO>()
            .IncludeBase<Rol, RolDTO>()
            .ForMember(
                dest => dest.Usuarios,
                opt => opt.MapFrom(src => src.usuarios)
            );
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();
            CreateMap<Categoria, CategoriaCrearDTO>().ReverseMap();
            CreateMap<MetodoPago, MetodoPagoDTO>().ReverseMap();
            CreateMap<MetodoPago, MetodoPagoCrearDTO>().ReverseMap();
            //mepeo de usuarios
            //crear usuario
            CreateMap<Usuario, UsuarioDTO>().ReverseMap();
            //listar usuario
            CreateMap<Usuario, ListarUsuarioDTO>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.rol))
                .ReverseMap();
            CreateMap<Usuario, UsuarioMiniDTO>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.rol));

            // mapping para DTO reducido dentro de Pedido
            CreateMap<Usuario, UsuarioMiniDTO>();
            //usuario actualizar
            CreateMap<UpdateUsuarioDTO, Usuario>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            //mapeo de productos
            CreateMap<Producto, ProductoDTO>().ReverseMap();
            CreateMap<Producto, ProductoMiniDTO>();
            CreateMap<ProductoConImagenDTO, Producto>();
            CreateMap<ProductoActualizarDTO, Producto>();

            // mapping para DTO de creación -> entidad Producto
            CreateMap<ProductoCreacionDTO, Producto>()
                .ForMember(dest => dest.id, opt => opt.Ignore())
                .ForMember(dest => dest.categoria, opt => opt.Ignore())
                .ForMember(dest => dest.id_categoria, opt => opt.MapFrom(src => src.id_categoria))
                .ReverseMap();

            //creacion de producto con categoria en DTO de salida
            CreateMap<Producto, ProductoConCategoriaDTO>()
                .ForMember(dest => dest.Categoria, opt => opt.MapFrom(src => src.categoria))
                .ReverseMap();

            CreateMap<MetodoPago, MetodoPagoDTO>().ReverseMap();
            CreateMap<Usuario, UsuarioConPedidosDTO>()
                .ForMember(dest => dest.Pedidos, opt => opt.MapFrom(src => src.pedidos))
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.rol))
                .ReverseMap();

            CreateMap<DetallePedido, DetalleResponseDTO>()
                .ForMember(dest => dest.producto, opt => opt.MapFrom(src => src.producto));


            CreateMap<Pedido, PedidoResponseDTO>()
                .ForMember(dest => dest.detalles, opt => opt.MapFrom(src => src.detalles_pedido))
                .ForMember(dest => dest.usuario, opt => opt.MapFrom(src => src.usuario))
                .ForMember(dest => dest.metodoPago, opt => opt.MapFrom(src => src.metodoPago));
            //mapeo de pedidos
            CreateMap<Pedido, PedidoDTO>().ReverseMap();
            CreateMap<UpdatePedidoDTO, Pedido>()
                .ForMember(dest => dest.detalles_pedido, opt => opt.Ignore())
                .ForMember(dest => dest.fecha_pedido, opt => opt.Ignore())
                .ForMember(dest => dest.id, opt => opt.Ignore());
            CreateMap<CrearPedidoDTO, Pedido>().ReverseMap();
            //mapeo de detalles de pedido
            CreateMap<DetallePedido, DetalleDTO>().ReverseMap();
            CreateMap<CrearDetalleDTO, DetallePedido>().ReverseMap();
            // PedidoRequestDTO.IdUsuario -> CrearPedidoDTO.id_usuario, IdMetodoPago -> id_metodo_pago
            CreateMap<PedidoRequestDTO, CrearPedidoDTO>()
                .ForMember(dest => dest.id_usuario, opt => opt.MapFrom(src => src.IdUsuario))
                .ForMember(dest => dest.id_metodo_pago, opt => opt.MapFrom(src => src.IdMetodoPago))
                .ForMember(dest => dest.total, opt => opt.Ignore()); // total lo calcula la lógica

            // DetalleRequestDTO.id (se asume id de producto) -> CrearDetalleDTO.id_producto
            CreateMap<DetalleRequestDTO, CrearDetalleDTO>()
                .ForMember(dest => dest.id_producto, opt => opt.MapFrom(src => src.id))
                .ForMember(dest => dest.cantidad, opt => opt.MapFrom(src => src.cantidad))
                .ForMember(dest => dest.subtotal, opt => opt.Ignore()) // subtotal lo calcula la lógica
                .ForMember(dest => dest.id_pedido, opt => opt.Ignore());
        }
    }
}