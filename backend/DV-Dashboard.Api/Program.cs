using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using DvDashboard.Api.Database.Repositories;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.Services;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Database;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Identity;
using DvDashboard.Api.Utils;
using Microsoft.AspNetCore.DataProtection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: "/app/logs/log-.json",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 28, // Keep logs for 4 weeks
        fileSizeLimitBytes: 50 * 1024 * 1024, // 50MB per file
        rollOnFileSizeLimit: true,
        shared: true,
        flushToDiskInterval: TimeSpan.FromSeconds(1),
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/app/keys"))
    .SetApplicationName("DvDashboard");

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IUriService>(o =>
{
    var accessor = o.GetRequiredService<IHttpContextAccessor>();
    var request = accessor.HttpContext?.Request;
    var uri = string.Concat(request?.Scheme, "://", request?.Host.ToUriComponent());
    return new UriService(uri);
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Prisma DV-Dashboard", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. 
                      Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

builder.Services.AddCors(policyBuilder =>
    policyBuilder.AddDefaultPolicy(policy =>
        policy.WithOrigins("*").AllowAnyMethod().AllowAnyHeader()
    )
);

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<ConfirmEmailDataProtectorTokenProvider<ApplicationUser>>("ConfirmEmail");

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    options.Tokens.EmailConfirmationTokenProvider = "ConfirmEmail";
});

builder.Services.Configure<ConfirmEmailDataProtectorTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromDays(14);
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AccessOrdersPolicy", policy =>
        policy.RequireAssertion(context =>
        {
            var user = context.User;

            if (user.IsInRole("Administrator") || user.IsInRole("Staff") || user.IsInRole("Bundesamt"))
            {
                return true;
            }

            if (user.IsInRole("Dioezesanverantwortliche"))
            {
                var cookingGroupClaim = user.FindFirst("CookingGroupId")?.Value;
                return !string.IsNullOrEmpty(cookingGroupClaim);
            }

            return false;
        })
    );
});

builder.Services.AddHttpClient("pretix", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Pretix:BaseUrl"]);
    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Token", builder.Configuration["Pretix:ApiToken"]);
});

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IOrdersRepository, OrdersRepository>();
builder.Services.AddScoped<IStaffOrdersRepository, StaffOrdersRepository>();
builder.Services.AddScoped<IMerchOrdersRepository, MerchOrdersRepository>();
builder.Services.AddScoped<ICookingGroupRepository, CookingGroupRepository>();
builder.Services.AddScoped<IDioezesanverbandRepository, DioezesanverbandRepository>();
builder.Services.AddScoped<IMerchWaitinglistEntriesRepository, MerchWaitinglistEntriesRepository>();
builder.Services.AddScoped<IWorkshopsRepository, WorkshopsRepository>();

builder.Services.AddScoped<TokenGenerator>();

builder.Services.AddScoped<IPretixOrdersService, PretixOrdersService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IUsersService, UsersService>();

//builder.Services.AddHostedService<PretixOrderFetchBackgroundService>();

var app = builder.Build();

app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

DatabaseInitializer.Initialize(app, builder.Configuration).Wait();

app.Run();
