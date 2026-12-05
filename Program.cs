
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configuración de errores y HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ==========================================
// MIDDLEWARE 1: MONITOREO DE RENDIMIENTO
// ==========================================

// Registra el tiempo de procesamiento de cada petición.
// Ayuda a identificar problemas de rendimiento y escalabilidad.
app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    context.Response.Headers.Append(
        "X-Server-Performance", "Tracking");

    await next();

    timer.Stop();

    var elapsedMs = timer.ElapsedMilliseconds;

    Console.WriteLine(
        $"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

// ==========================================
// MIDDLEWARE 2: SITEMAP DINÁMICO
// ==========================================

// Genera el mapa del sitio en XML sin crear un archivo físico.
// Facilita que los buscadores encuentren las páginas del negocio.
app.Map("/sitemap.xml", (appBuilder) =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml";

        var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";

        var sitemapContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
    <url>
        <loc>{baseUrl}/</loc>
        <priority>1.0</priority>
    </url>
    <url>
        <loc>{baseUrl}/Productos</loc>
        <priority>0.8</priority>
    </url>
    <url>
        <loc>{baseUrl}/Productos/Ofertas</loc>
        <priority>0.9</priority>
    </url>
    <url>
        <loc>{baseUrl}/promociones-del-mes/barrio-norte</loc>
        <priority>0.9</priority>
    </url>
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

// ==========================================
// CONFIGURACIÓN MVC
// ==========================================

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
