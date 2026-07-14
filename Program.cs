using CutomAuthorizationFilter.Models;
using CutomAuthorizationFilter.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddDbContextPool<CompanyContext>(opt=>opt.UseSqlServer(builder.Configuration.GetConnectionString("scon")));
builder.Services.AddScoped<IProduct, ProductRepo>();
builder.Services.AddScoped<IUser, UserRepo>();
var app = builder.Build();

//area
app.MapControllerRoute("custom", "{area:exists}/{controller=Home}/{action=Index}");

//regular routing
app.MapDefaultControllerRoute();

app.Run();
