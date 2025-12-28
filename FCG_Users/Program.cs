using Amazon.XRay.Recorder.Core;
using Amazon.XRay.Recorder.Handlers.AwsSdk;
using FCG_Users.Data;
using FCG_Users.Models;
using FCG_Users.Repositories;
using FCG_Users.Repositories.Interface;
using FCG_Users.Services;
using FCG_Users.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Inicializa o X-Ray com as configurações do appsettings.json
AWSXRayRecorder.InitializeInstance(builder.Configuration);
// Registra o rastreamento para todos os clientes AWS
AWSSDKHandler.RegisterXRayForAllServices();

builder.WebHost.UseUrls("http://+:80");

//builder.Services.AddDbContext<UsuariosDbContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("UsuariosDb")));

builder.Services.AddDbContext<UsuariosDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("UsuariosDb"));
    // Adiciona o rastreamento de SQL ao X-Ray
    options.AddXRayInterceptor();
});

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddEndpointsApiExplorer();

#region "Swagger"

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fiap Cloud Games (FCG) - User Service",
        Description = "Plataforma de venda de jogos digitais. Grupo Tech Challenge 8NETT.",
        Contact = new OpenApiContact()
        {
            Name = "Grupo 149, RMs: 364460, 364901, 362661, 363924, 363080",
            Email = "wilson.carvalhais@gmail.com; rodrigomelos@outlook.com.br; felipe.lima1996@hotmail.com; rafaelhvasconcelos@hotmail.com; bruno_murata@hotmail.com",
        },

        License = new OpenApiLicense()
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        },
        Version = "Fase 3"
    });
});

#endregion

var app = builder.Build();

// O nome "FCG-Users-API" é como ele aparecerá no console da AWS
app.UseXRay("FCG-Users-API");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fiap Cloud Games (FCG) v1");
});

app.MapGet("/api/usuarios", async (IUsuarioService service) =>
{
    var usuarios = await service.ListarUsuariosAsync();
    return Results.Ok(usuarios);
});

app.MapGet("/api/usuarios/{id}", async (int id, IUsuarioService service) =>
{
    var usuario = await service.BuscarPorIdAsync(id);
    return usuario is null ? Results.NotFound() : Results.Ok(usuario);
});

app.MapPost("/api/usuarios", async (Usuario usuario, IUsuarioService service) =>
{
    await service.CriarUsuarioAsync(usuario);
    return Results.Created($"/api/usuarios/{usuario.Id}", usuario);
});

app.MapPost("/api/usuarios/cadastroEmMassa", async (IUsuarioRepository repo) =>
{
    var usuariosParaCadastrar = SeedData.GetUsuarios();
    foreach (var usuario in usuariosParaCadastrar)
    {
        usuario.Id = 0;
    }
    await repo.AddRangeAsync(usuariosParaCadastrar);
    return Results.Ok(new { Mensagem = $"{usuariosParaCadastrar.Count()} usuários cadastrados com sucesso!" });
});

app.MapPut("/api/usuarios/{id}", async (int id, Usuario usuario, IUsuarioService service) =>
{
    if (id != usuario.Id) return Results.BadRequest();
    await service.AtualizarUsuarioAsync(usuario);
    return Results.NoContent();
});

app.MapDelete("/api/usuarios/{id}", async (int id, IUsuarioService service) =>
{
    await service.RemoverUsuarioAsync(id);
    return Results.NoContent();
});

app.Run();