using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SafeVaultBlazor.Services;
using SafeVaultBlazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
// // filepath: SafeVaultBlazor/Program.cs
// // ...existing code...
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5209") });
// // ...existing code...// filepath: SafeVaultBlazor/Program.cs
// ...existing code...
// builder.Services.AddScoped(sp =>
//     new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<InputValidator>();

await builder.Build().RunAsync();
