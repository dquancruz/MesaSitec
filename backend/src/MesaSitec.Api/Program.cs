using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using MesaSitec.Api.Middleware;
using MesaSitec.Api.Seguridad;
using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Servicios;
using MesaSitec.Infraestructura.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyFrontend = "Frontend";

// --- Persistencia ---
builder.Services.AddDbContext<MesaSitecDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<MesaSitecDbContext>());

// --- Seguridad ---
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUsuario, HttpCurrentUsuario>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

// --- Casos de uso ---
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<SolicitudService>();
builder.Services.AddScoped<UsuariosService>();

// --- Autenticación JWT ---
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Secret.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";
                var problema = new ErrorRespuestaDto
                {
                    Type = "https://mesasitec.local/errores/no-autenticado",
                    Title = "No autenticado",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "Token ausente, inválido o expirado.",
                    Codigo = "NO_AUTENTICADO"
                };
                await context.Response.WriteAsJsonAsync(problema);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/problem+json";
                var problema = new ErrorRespuestaDto
                {
                    Type = "https://mesasitec.local/errores/operacion-no-permitida",
                    Title = "Operación no permitida",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "Tu rol no permite esta operación.",
                    Codigo = "OPERACION_NO_PERMITIDA"
                };
                await context.Response.WriteAsJsonAsync(problema);
            }
        };
    });

builder.Services.AddAuthorization();

// --- Manejo global de errores (ninguna excepción no controlada llega al cliente con stack trace) ---
builder.Services.AddExceptionHandler<DominioExceptionHandler>();
builder.Services.AddExceptionHandler<ExcepcionGenericaHandler>();
builder.Services.AddProblemDetails();

// --- CORS ---
var frontendOrigin = builder.Configuration["Cors:FrontendOrigin"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyFrontend, policy =>
        policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod());
});

// --- Controllers / JSON (camelCase ya es el default; se agrega enum-as-string) ---
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState
            .Where(kvp => kvp.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        var problema = new ErrorRespuestaDto
        {
            Type = "https://mesasitec.local/errores/validacion",
            Title = "Error de validación",
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = "Uno o más campos no son válidos.",
            Codigo = "VALIDACION",
            Errores = errores
        };

        return new UnprocessableEntityObjectResult(problema)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MesaSitec API", Version = "v1" });

    // Sin esto, Swashbuckle marca todo string/DTO como nullable en el esquema, ignorando las
    // anotaciones de nullable reference types del proyecto (<Nullable>enable</Nullable>). Importa
    // porque el esquema OpenAPI es la fuente de los tipos TypeScript generados para el frontend.
    options.SupportNonNullableReferenceTypes();

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega el JWT obtenido en /auth/login (sin el prefijo 'Bearer ')."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseExceptionHandler(_ => { });

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(CorsPolicyFrontend);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// --- Migraciones automáticas + siembra determinística al arrancar (sección 6.3) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MesaSitecDbContext>();
    await db.Database.MigrateAsync();

    var seedFechaBaseRaw = app.Configuration["SEED_FECHA_BASE"] ?? "2026-01-15T08:00:00Z";
    var seedFechaBase = DateTime.Parse(
        seedFechaBaseRaw,
        CultureInfo.InvariantCulture,
        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);

    await SeedData.EnsureSeedAsync(db, seedFechaBase);
}

app.Run();

/// <summary>Necesario para que WebApplicationFactory&lt;Program&gt; funcione en tests de integración futuros.</summary>
public partial class Program;
