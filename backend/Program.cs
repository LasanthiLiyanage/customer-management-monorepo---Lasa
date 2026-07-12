using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=customers.db"));
builder.Services.AddCors(options => {
    options.AddPolicy("DevPolicy", policy => {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); 
}
app.UseCors("DevPolicy");
app.MapGet("/api/customers", async (AppDbContext db) => Results.Ok(await db.Customers.ToListAsync()));
app.MapPost("/api/customers", () => Results.StatusCode(501));
app.Run();
