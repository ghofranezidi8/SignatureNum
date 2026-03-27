using Blazored.Toast;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using SignatureNumerique.Frontend;          
using SignatureNumerique.Frontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");        
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHttpClient<MemberApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7122/");
});

builder.Services.AddMudServices();
builder.Services.AddBlazoredToast();

await builder.Build().RunAsync();