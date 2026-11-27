using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services;
using OnGaki_Server.Services.AIAgentServices;
using OnGaki_Server.Services.AlbumServices;
using OnGaki_Server.Services.ArtistService;
using OnGaki_Server.Services.AuthServices;
using OnGaki_Server.Services.HomeDashServices;
using OnGaki_Server.Services.ListenServices;
using OnGaki_Server.Services.SearchServices;
using OnGaki_Server.Services.TrackServices;
using OnGaki_Server.Services.UserServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();


builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

//auth
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<JwtService>();
builder.Services.Configure<AuthSettings>(
    builder.Configuration.GetSection("AuthSettings")
);

//album
builder.Services.AddScoped<AlbumAvailabilityService>();
builder.Services.AddScoped<IAlbumService, AlbumService>();

//artist
builder.Services.AddScoped<IArtistService, ArtistService>();

//track
builder.Services.AddScoped<TrackAvailabilityService>();
builder.Services.AddScoped<ITrackService, TrackService>();
    //Listen
builder.Services.AddScoped<ListenService>();

//search
builder.Services.AddScoped<ISearchService, SearchService>();

// Local AI agent: converts natural language to a track search phrase.
builder.Services.Configure<LocalLlmOptions>(
    builder.Configuration.GetSection("LocalLlm"));

builder.Services.AddHttpClient<IAIAgentService, AIAgentService>((services, client) =>
{
    var options = services.GetRequiredService<Microsoft.Extensions.Options.IOptions<LocalLlmOptions>>().Value;
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

//user
builder.Services.AddScoped<IUserService, UserService>();

//home dash
builder.Services.AddScoped<IHomeDashService, HomeDashService>();

//db
builder.Services.AddDbContext<OnGakiDbContext>();

//upload service
builder.Services.AddScoped<UploadService>();

var secretKey = builder.Configuration["AuthSettings:SecretKey"];

if (string.IsNullOrWhiteSpace(secretKey))
{
    throw new InvalidOperationException(
        "Не задан AuthSettings:SecretKey");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            // Текущий JwtService не задаёт issuer и audience.
            ValidateIssuer = false,
            ValidateAudience = false,

            NameClaimType = "Username",
            RoleClaimType = "Role"
        };
    });

builder.Services.AddAuthorization();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var uploads = scope.ServiceProvider.GetRequiredService<UploadService>();
    var contentTypes = new FileExtensionContentTypeProvider(
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".webp"] = "image/webp"
        });

    foreach (var category in new[] { "albums", "artists" })
    {
        var imagesPath = Path.Combine(uploads.MediaRoot, "uploads", category);
        Directory.CreateDirectory(imagesPath);
        var provider = new PhysicalFileProvider(imagesPath);
        app.Lifetime.ApplicationStopped.Register(provider.Dispose);

        app.Map($"/uploads/{category}", images =>
        {
            images.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = provider,
                ContentTypeProvider = contentTypes
            });
            images.Run(context =>
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return Task.CompletedTask;
            });
        });
    }
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
