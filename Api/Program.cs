using Aplication.Mapping;
using Aplication.UseCases;
using Domain.Interfaces;
using Infrastructure.DATA;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});
//conecction string
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    b => b.MigrationsAssembly("Infrastructure"))
);

//AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
//repositories
builder.Services.AddScoped<ICategoria, CategoriaRepositorio>();
builder.Services.AddScoped<IRol, RolRepositorio>();
builder.Services.AddScoped<IMetodoPago, MetodoPagoRepositorio>();
builder.Services.AddScoped<IUsuario, UsuarioRepositorio>();
builder.Services.AddScoped<IProducto, ProductoRepositorio>();
builder.Services.AddScoped<IPedido, PedidoRepositorio>();
builder.Services.AddScoped<IDetallePedido, DetalleRepositorio>();

//casos de uso
//categorias
builder.Services.AddScoped<CrearCategoria>();
//roles
builder.Services.AddScoped<CrearRol>();
//metodos de pago
builder.Services.AddScoped<CrearMetodoPago>();
//usuarios
builder.Services.AddScoped<CrearUsuario>();
builder.Services.AddScoped<ActualizarUsuario>();
//productos
builder.Services.AddScoped<CrearProducto>();
builder.Services.AddScoped<ActualizarProducto>();
//pedidos
builder.Services.AddScoped<CrearPedido>();
builder.Services.AddScoped<ActualizarPedido>();
builder.Services.AddScoped<RegistrarPedido>();
//detalles de pedido
builder.Services.AddScoped<CrearDetalle>();
//habilitar los archivos
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Evita la excepción por ciclos de referencia al serializar
        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        opts.JsonSerializerOptions.WriteIndented = true;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddOpenApi();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        // Esta línea le dice a Swagger UI dónde encontrar el archivo de especificación.
        options.SwaggerEndpoint("/openapi/v1.json", "v1");

        // Opcional: Para que Swagger UI se abra en la raíz (ej: https://localhost:7001/)
        // options.RoutePrefix = string.Empty; 
    });
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.MapControllers();

app.Run();


