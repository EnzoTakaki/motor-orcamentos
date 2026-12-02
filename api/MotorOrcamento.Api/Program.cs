using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MotorOrcamento.Api.Data;
using MotorOrcamento.Api.Infra;
using MotorOrcamento.Api.Repositories;
using MotorOrcamento.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controllers + JSON (enums como texto: "Pequena", "BRL", "Pleno"...) ----------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ---------- ORM: Entity Framework Core + SQLite ----------
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- Injeção de dependência (Scoped = uma instância por requisição) ----------
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IClienteRepository, ClienteRepositoryEf>();
builder.Services.AddScoped<IOrcamentoRepository, OrcamentoRepositoryEf>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IOrcamentoService, OrcamentoService>();
builder.Services.AddSingleton<ICalculadoraOrcamento, CalculadoraOrcamento>(); // sem estado: pode ser Singleton
// Fluxo: Controller -> Service -> Repository -> AppDbContext (EF) -> SQLite

// ---------- Erros como ProblemDetails ----------
builder.Services.AddExceptionHandler<TratadorDeErros>();
builder.Services.AddProblemDetails();

// ---------- CORS: libera o site Next.js a chamar a API ----------
var origens = builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? ["http://localhost:3000"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));

// ---------- Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Aplica as migrations pendentes ao iniciar (cria o banco na primeira execução)
using (var escopo = app.Services.CreateScope())
{
    escopo.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
