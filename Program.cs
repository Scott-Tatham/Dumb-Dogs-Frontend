namespace DumbDogsFrontend
{
    using BlazorBlueprint.Components;
    using Microsoft.AspNetCore.Components.Web;
    using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
    
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="arguments"> The arguments passed to the application. </param>
        public static async Task Main(string[] arguments)
        {
            WebAssemblyHostBuilder webAssemblyHostBuilder = WebAssemblyHostBuilder.CreateDefault(arguments);
            webAssemblyHostBuilder.RootComponents.Add<Application>("#application");
            webAssemblyHostBuilder.RootComponents.Add<HeadOutlet>("head::after");

            webAssemblyHostBuilder.Services.AddScoped(_ => new HttpClient
            {
                BaseAddress = new Uri(webAssemblyHostBuilder.HostEnvironment.BaseAddress)
            });
            
            webAssemblyHostBuilder.Services.AddBlazorBlueprintComponents();

            await webAssemblyHostBuilder.Build().RunAsync();
        }
    }
}