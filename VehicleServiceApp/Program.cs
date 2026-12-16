using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Session configuration
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Enable Session
app.UseSession();
//app.UseAuthentication();
// Authentication check and browser cache prevention
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";

    bool isAdmin = path.StartsWith(
        "/Admin", StringComparison.OrdinalIgnoreCase);

    bool isCustomer = path.StartsWith(
        "/Customer", StringComparison.OrdinalIgnoreCase);

    if (isAdmin || isCustomer)
    {
        // Prevent browser caching
        context.Response.Headers["Cache-Control"] =
            "no-store, no-cache, must-revalidate,max-age=0";

        context.Response.Headers["Pragma"] = "no-cache";
        context.Response.Headers["Expires"] = "0";

        // Get logged-in user type
        string? userType =
            context.Session.GetString("Usertype");

        // Check whether user is logged in
        if (string.IsNullOrEmpty(userType))
        {
            context.Response.Redirect("/Account/Login");
            return;
        }

        // Admin page access
        if (isAdmin && userType != "Admin")
        {
            context.Response.Redirect("/Account/Login");
            return;
        }

        // Customer page access
        if (isCustomer && userType != "Customer")
        {
            context.Response.Redirect("/Account/Login");
            return;
        }
    }

    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
