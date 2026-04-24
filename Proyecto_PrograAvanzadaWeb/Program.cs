using Proyecto_PrograAvanzadaWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<CatalogoService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});
builder.Services.AddHttpClient<AuthService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});
builder.Services.AddHttpClient<ReservaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});

builder.Services.AddHttpClient<PrestamoService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});

builder.Services.AddHttpClient<ImagenService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});

builder.Services.AddHttpClient<ResenaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7115/");
});



builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();