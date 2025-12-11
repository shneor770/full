using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TimeTable.Core.Factories;
using TimeTable.Services;
using TimeTable.UI.Utils;

namespace TimeTable
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddScoped<PopupService>();
            builder.Services.AddScoped<WindowManager>();
            builder.Services.AddScoped<PanelFactory>();


            await builder.Build().RunAsync();
        }
    }
}
