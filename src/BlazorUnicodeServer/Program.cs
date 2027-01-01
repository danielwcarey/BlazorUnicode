var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var path = context.Request.Path.Value ?? "";
        var isFramework = context.Request.Path.StartsWithSegments("/_framework");
        if (context.Response.StatusCode == StatusCodes.Status404NotFound &&
            isFramework)
        {
            context.Response.Headers.CacheControl = "no-store";
        }
        else if (context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true ||
                 (!isFramework && (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) ||
                                   path.EndsWith(".css", StringComparison.OrdinalIgnoreCase) ||
                                   path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
                                   path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))))
        {
            context.Response.Headers.CacheControl = "no-cache";
        }

        return Task.CompletedTask;
    });
    await next();
});

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapDefaultEndpoints();
app.MapFallbackToFile("index.html");

app.Run();
