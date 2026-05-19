using DL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "yourdomain.com",
            ValidAudience = "yourdomain.com",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("A3wbefkKnXylMeM8NNTb58FOhUn6c57aqVBdYTI69nMNJYnlZT1yXcktbQXqQc7qdZkuwA0mt8fA22WUlxE8TbMboosA8Bsi"))
        };
    });


// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5075")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:2030/Swagger")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var conString = builder.Configuration.GetConnectionString("ConnectionDB");
builder.Services.AddDbContext<FbatallaProgramacionNcapasContext>(options =>
    options.UseSqlServer(conString));


builder.Services.AddScoped<BL.Empleado>();
builder.Services.AddScoped<BL.Usuario>();
builder.Services.AddScoped<BL.Login>();
builder.Services.AddScoped<BL.LoginEmpleado>();
builder.Services.AddScoped<BL.Permisos>();


builder.Services.AddScoped<BL.Departamento>();
builder.Services.AddScoped<SL_API.Controllers.EmpleadosAPIController>();
builder.Services.AddScoped<SL_API.Controllers.LoginController>();
builder.Services.AddScoped<SL_API.Controllers.UsuarioController>();
builder.Services.AddScoped<SL_API.Controllers.LoginEmpleadosController>();




builder.Services.AddAuthorization();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
