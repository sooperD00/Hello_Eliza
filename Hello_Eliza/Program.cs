using Microsoft.AspNetCore.Http.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();

var app = builder.Build();

// .me and .si are other names for hello-eliza.net: same page, one address.
// Runs first, so the other two names never do anything but redirect.
string[] otherNames = ["hello-eliza.me", "hello-eliza.si"];
app.Use(async (context, next) =>
{
    if (otherNames.Contains(context.Request.Host.Host, StringComparer.OrdinalIgnoreCase))
    {
        context.Response.Redirect("https://hello-eliza.net" + context.Request.GetEncodedPathAndQuery(), permanent: true);
        return;
    }
    await next(context);
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Ascii/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Railway asks here before it sends visitors to a new deploy
app.MapHealthChecks("/health");

// Controller route
app.MapControllerRoute(
    name: "default",
	pattern: "{controller=Ascii}/{action=Input}/{id?}")
    .WithStaticAssets();

// Blog routes
app.MapControllerRoute(
    name: "essays",  // Essay list
    pattern: "essays",
    defaults: new { controller = "Essay", action = "Index" });

app.MapControllerRoute(
    name: "essay-detail",  // Essay detail (slug required)
    pattern: "essays/{slug}",
    defaults: new { controller = "Essay", action = "Detail" });

app.MapControllerRoute(
    name: "blogs",  // Alias for discovery
    pattern: "blogs/{slug?}",
    defaults: new { controller = "Essay", action = "Index" });

app.MapControllerRoute(
    name: "terminal",  // Like home, but you had to find it
    pattern: "terminal",
    defaults: new { controller = "Ascii", action = "Input" });

app.MapControllerRoute(
    name: "cave",
    pattern: "cave",
    defaults: new { controller = "Ascii", action = "Cave" });

app.MapControllerRoute(
    name: "privacy",
    pattern: "privacy",
    defaults: new { controller = "Ascii", action = "Privacy" });

app.Run();
