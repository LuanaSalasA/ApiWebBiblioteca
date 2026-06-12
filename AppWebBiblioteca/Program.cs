using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();




//configuracion del esquema autenticacion por medio de cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(
    config => {
        config.Cookie.Name = "UserLoginCookie";
        config.LoginPath = "/Users/Login";
        config.Cookie.HttpOnly = true;
        config.ExpireTimeSpan =TimeSpan.FromMinutes(5);
        config.AccessDeniedPath = "/Users/AccesDenied";
        config.SlidingExpiration = true;
    }
);

//requerido para almacenar la sesion en memoria
builder.Services.AddDistributedMemoryCache();

//se agrega la autenticacion de cookie por inicio de sesión
builder.Services.AddSession(options => { 
    options.IdleTimeout = TimeSpan.FromMinutes(5);
    options.Cookie.HttpOnly= true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient();






var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();



//Se habilita la autenticacion por inicio de sesion
app.UseSession();
app.UseAuthentication();

//fin de lo nuevo

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
