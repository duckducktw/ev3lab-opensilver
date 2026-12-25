using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using OpenSilver.WebAssembly;

namespace Ev3LabHost.Browser.Pages
{
    [Route("/")]
    public class Index : ComponentBase, IDisposable
    {
        public class IdBFileEntry
        {
            public string path { get; set; }
            public string data { get; set; }
        }

        [Inject]
        public NavigationManager Nav { get; set; }

        [Inject]
        public IJSRuntime JS { get; set; }

        private DotNetObjectReference<Index> _menuRef;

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
                Console.WriteLine(text);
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
            using var http = new HttpClient { BaseAddress = new Uri(Nav.BaseUri), Timeout = System.Threading.Timeout.InfiniteTimeSpan };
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

        private async Task RestoreProjectsFromIdbAsync()
        {
            Directory.CreateDirectory("/LEGO/Projects");
            Directory.CreateDirectory("/LEGO/Projects/Compiled");
            try
            {
                var entries = await JS.InvokeAsync<List<IdBFileEntry>>("ev3IdbGetAll");
                if (entries == null || entries.Count == 0)
                {
                    return;
                }
                int restored = 0;
                foreach (var entry in entries)
                {
                    if (string.IsNullOrEmpty(entry?.path) || entry.data == null)
                    {
                        continue;
                    }
                    string dir = Path.GetDirectoryName(entry.path);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    File.WriteAllBytes(entry.path, Convert.FromBase64String(entry.data));
                    restored++;
                }
                Console.WriteLine($"[IDB] Restored {restored} file(s) into MEMFS.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[IDB] Restore failed: " + ex.Message);
            }
        }

        [JSInvokable]
        public Task ExecuteMenuCommand(string tag)
        {
            try
            {
                NationalInstruments.X3.TestApp.App.ExecuteBrowserMenuCommand(tag);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[MENU] Error executing " + tag + ": " + ex);
            }
            return Task.CompletedTask;
        }

        protected async override Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Expose browser origin so Client.GetUriForFileRead can resolve MEMFS /LEGO/MINDSTORMS EV3/Resources/* via HTTP
            Environment.SetEnvironmentVariable("EV3_BASE_URI", Nav.BaseUri);
            try
            {
                await ExtractResourcesAsync();
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("ExtractResources failed: " + ex);
            }
            await RestoreProjectsFromIdbAsync();
            try
            {
                _menuRef = DotNetObjectReference.Create(this);
                await JS.InvokeVoidAsync("ev3RegisterMenuHandler", _menuRef);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[MENU] Registration failed: " + ex.Message);
            }
            await Runner.RunApplicationAsync<NationalInstruments.X3.TestApp.App>();
        }

        public void Dispose()
        {
            _menuRef?.Dispose();
        }
    }
}
