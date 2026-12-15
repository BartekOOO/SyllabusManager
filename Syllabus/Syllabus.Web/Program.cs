using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Syllabus.Web;
using Syllabus.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// adres API jest w wwwroot/appsettings.json
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiUrl"]!)
});
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<SyllabusListState>();

await builder.Build().RunAsync();
