using Connect.Empresas;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEmpresas(builder.Configuration);

var app = builder.Build();
app.MapEmpresas();
app.Run();