using System.Text.Json.Serialization;
using BusinessObject.VM;
using DataAccess;
using FuNewsRazor;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Repository;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
});
var connectionStrings = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FunewsManagementContext>(options => options.UseSqlServer(connectionStrings));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Authentication/Login";  
        options.LogoutPath = "/Authentication/Logout"; 
        options.AccessDeniedPath = "/Authentication/AccessDenied";
    });

builder.Services.AddSignalR();
builder.Services.AddSingleton<SignalRServer>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton<RoleServices>();
builder.Services.AddAuthorization();

builder.Services.AddTransient<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddTransient<IAccountRepository, AccountRepository>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<IReportRepository, ReportRepository>();
builder.Services.AddTransient<ITagRepository, TagRepository>();

builder.Services.AddScoped<AccountDAO>();
builder.Services.AddScoped<CategoryDAO>();
builder.Services.AddScoped<NewsArticleDAO>();
builder.Services.AddScoped<ReportDAO>();
builder.Services.AddScoped<TagDAO>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<AccountViewModel.AccountLogin>(
    option =>
    {
        var admin = builder.Configuration.GetSection("AccountAdmin");
        return new AccountViewModel.AccountLogin()
        {
            AccountEmail = admin["Email"],
            Password = admin["Password"]
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapHub<SignalRServer>("/signalRServer");

app.Run();