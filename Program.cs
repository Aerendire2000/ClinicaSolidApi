using ClinicaSolidApi.Data;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Repositories;
using ClinicaSolidApi.Services;
using ClinicaSolidApi.Services.Descuentos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClinicaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// D - Inversion de dependencias: cuando alguien pida la interfaz se le da la clase concreta
builder.Services.AddScoped<IPacienteRepositorio, PacienteRepositorio>();
builder.Services.AddScoped<IMedicoRepositorio, MedicoRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<CitaRepositorio>();
builder.Services.AddScoped<ICitaLecturaRepositorio>(sp => sp.GetRequiredService<CitaRepositorio>());
builder.Services.AddScoped<ICitaEscrituraRepositorio>(sp => sp.GetRequiredService<CitaRepositorio>());
builder.Services.AddScoped<ICitaServicio, CitaServicio>();
builder.Services.AddScoped<ITokenServicio, TokenServicio>();

// O - para agregar un descuento nuevo solo se crea la clase y se registra aqui
builder.Services.AddScoped<IDescuento, SinDescuento>();
builder.Services.AddScoped<IDescuento, DescuentoEsSalud>();
builder.Services.AddScoped<IDescuento, DescuentoSeguroPrivado>();
builder.Services.AddScoped<IDescuento, DescuentoAdultoMayor>();

var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// boton Authorize en swagger para pegar el token
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega solo el token, sin la palabra Bearer"
    });
    options.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()
    });
});

var app = builder.Build();

// manejador global de errores
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var error = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
        await context.Response.WriteAsJsonAsync(new
        {
            Mensaje = "Ocurrio un error en el servidor.",
            Detalle = error?.Message,
            HoraUTC = DateTime.UtcNow
        });
    });
});

// crea la base de datos y aplica las migraciones al iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicaDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
