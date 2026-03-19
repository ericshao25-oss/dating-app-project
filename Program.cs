using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Hubs;
using MyPersonalSite.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllers();

builder.Services.AddSignalR();
builder.Services.AddHostedService<MatchmakingService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"];
    options.ClientId = builder.Configuration["Auth0:ClientId"];
    options.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
    options.OpenIdConnectEvents = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            
            var db = context.HttpContext.RequestServices.GetRequiredService<MyPersonalSite.Data.MyDbContext>();
            var userId = context.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var userExists = await db.Users.AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                context.Properties.RedirectUri = "/CreateProfile";
            }
        }
    };
});


builder.Services.AddDbContext<MyPersonalSite.Data.MyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseSnakeCaseNamingConvention()
);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseCors("VueFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages()
   .WithStaticAssets();

app.MapControllers();
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
