using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using eDorReport;
using eDorReport.Services;
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

builder.Services.AddScoped<ZipService>();
builder.Services.AddScoped<XmlParserService>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<CompletenessService>();


await builder.Build().RunAsync();
