using MinimalApi.Basic.Data;
using MinimalApi.Basic.Endpoints;
using MinimalApi.Basic.Services.Implementation;
using MinimalApi.Basic.Services.Interfaces;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// database
builder.Services.AddSingleton<ApplicationDbContext>();
builder.Services.AddScoped<IProductService, ProductService>();

// Logs
builder.Logging.ClearProviders();

// builder.Services.AddDbContext<ApplicationDbContext>(opt =>
//     opt.UseSqlServer(builder.Configuration.GetConnectionString("MinimalApiDb"))
// );

// validaciones
builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    // app.MapScalarApiReference(options =>
    // {
    //     options.OpenApiRoutePattern = "api/document.json";
    //     options.Title = "Weather Forecast API Sample";
    //     options.Theme = ScalarTheme.Default;
    //     options.Favicon = "/favicon.svg";
    //     options.Layout = ScalarLayout.Modern;
    //     options.DarkMode = true;
    //     options.CustomCss = "* { font-family: 'Monaco'; }";
    //     options.Metadata = new Dictionary<string, string>()
    //     {
    //         { "ogDescription", "Open Graph description" },
    //         { "ogTitle", "Open Graph title" },
    //         { "twitterCard", "summary_large_image" },
    //         { "twitterSite", "https://example.com/api" },
    //         { "twitterTitle", "My Api documentation" },
    //         { "twitterDescription", "This is the description for the twitter card" },
    //         {
    //             "twitterImage",
    //             "https://dotnet.microsoft.com/blob-assets/images/illustrations/swimlane-build-scalable-web-apps.svg"
    //         },
    //     };
    // });
}

app.UseHttpsRedirection();

app.MapProductEndpoints();

app.Run();

// los logs se guardan en otra maquina
