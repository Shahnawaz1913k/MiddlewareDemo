var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Middleware 1: Logs all requests.
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
});

//Middleware 2: Simple authentication check.

app.Use(async (context, next) =>
{
    if (context.Request.Query.TryGetValue("auth", out var authkey) && authkey == "secret")
    {
        await next();
    }
    else
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized Access ");
    }
});

// Middleware 3: Serving static files from wwwroot folder.
app.UseStaticFiles();

app.MapGet("/", () => "Authorization Successfull !! Hello World..!");

app.Run();
