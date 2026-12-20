using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using OpenSilver.WebAssembly;

namespace Ev3LabHost.Browser.Pages
{
    [Route("/")]
    public class Index : ComponentBase
    {
        [Inject]
        public NavigationManager Nav { get; set; }

        [Inject]
        public IJSRuntime JS { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder __builder)
        {
        }

        private async Task ShowErrorAsync(string text)
        {
            try
            {
                await JS.InvokeVoidAsync("eval", "document.body.insertAdjacentHTML('beforeend', '<pre style=\"position:fixed;top:0;left:0;z-index:99999;background:#fff;color:#c00;font:12px monospace;white-space:pre-wrap\">' + document.createTextNode(" + System.Text.Json.JsonSerializer.Serialize(text) + ").textContent + '</pre>')");
            }
            catch
            {
                System.Console.WriteLine(text);
            }
        }

        private async Task ExtractResourcesAsync()
        {
            const string root = "/LEGO/MINDSTORMS EV3";
            Directory.CreateDirectory(root + "/Silverlight/Languages/en-US");
            if (Directory.Exists(root + "/Resources"))
            {
                return;
            }
            using var http = new HttpClient { BaseAddress = new System.Uri(Nav.BaseUri), Timeout = System.Threading.Timeout.InfiniteTimeSpan };
            var bytes = await http.GetByteArrayAsync("ev3res.zip");
            using var ms = new MemoryStream(bytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
            foreach (var entry in zip.Entries)
            {
                var dest = root + "/" + entry.FullName;
                if (entry.FullName.EndsWith("/"))
                {
                    Directory.CreateDirectory(dest);
                    continue;
                }
                var dir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                using var fs = File.Create(dest);
                using var src = entry.Open();
                src.CopyTo(fs);
            }
        }

        protected async override Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Expose browser origin so Client.GetUriForFileRead can resolve MEMFS /LEGO/MINDSTORMS EV3/Resources/* via HTTP
            System.Environment.SetEnvironmentVariable("EV3_BASE_URI", Nav.BaseUri);
            try
            {
                await ExtractResourcesAsync();
            }
            catch (System.Exception ex)
            {
                await ShowErrorAsync("ExtractResources failed: " + ex);
            }
            await Runner.RunApplicationAsync<NationalInstruments.X3.TestApp.App>();
        }
    }
}
