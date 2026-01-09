using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using MCTicket.Components;
using MCTicket.Services;
using MCTicket.Data; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(sp.GetRequiredService<NavigationManager>().BaseUri)
    });


builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<BookingStateService>();
builder.Services.AddScoped<StorageService>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    
    context.Database.Migrate();

    
    if (!context.Trips.Any())
    {
        
        var filePath = Path.Combine(app.Environment.WebRootPath, "data", "trips.json");

        if (File.Exists(filePath))
        {
            var jsonContent = File.ReadAllText(filePath);
            var trips = System.Text.Json.JsonSerializer.Deserialize<List<MCTicket.Models.Trip>>(jsonContent);
            if (trips != null)
            {
                context.Trips.AddRange(trips);
                context.SaveChanges();
            }
        }
    }
}


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();