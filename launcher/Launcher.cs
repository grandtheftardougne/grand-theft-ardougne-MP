// Kleine Windows-launcher: pakt index.html uit (zit ingebakken in de exe)
// en opent het als los app-venster (Chrome/Edge in --app modus, zonder adresbalk).
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using System.Reflection;
using System.Windows.Forms;

class Launcher
{
    [STAThread]
    static void Main()
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GrandTheftArdougne");
        Directory.CreateDirectory(dir);
        string html = Path.Combine(dir, "index.html");
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("index.html"))
        using (FileStream f = File.Create(html)) s.CopyTo(f);

        string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string[] browsers = {
            Path.Combine(pf86, @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(pf, @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(pf, @"Google\Chrome\Application\chrome.exe"),
            Path.Combine(pf86, @"Google\Chrome\Application\chrome.exe"),
            Path.Combine(la, @"Google\Chrome\Application\chrome.exe"),
        };
        // Lokale webserver: YouTube weigert embeds vanaf file:// (fout 153), via http://localhost werkt het wel.
        byte[] data = File.ReadAllBytes(html);
        HttpListener hl = null; string url = null;
        for (int port = 8765; port < 8775 && hl == null; port++)
        {
            try { var t = new HttpListener(); t.Prefixes.Add("http://localhost:" + port + "/"); t.Start(); hl = t; url = "http://localhost:" + port + "/"; }
            catch { }
        }
        if (hl != null)
        {
            var th = new Thread(() => {
                while (true)
                {
                    try {
                        var c = hl.GetContext();
                        if (c.Request.Url.AbsolutePath == "/slots")
                        {
                            // Personage-slots in een bestand, onafhankelijk van poort/browserprofiel
                            string sf = Path.Combine(dir, "slots.json"); byte[] sb;
                            if (c.Request.HttpMethod == "POST")
                            {
                                using (var ms = new MemoryStream()) { c.Request.InputStream.CopyTo(ms); File.WriteAllBytes(sf, ms.ToArray()); }
                                sb = new byte[0];
                            }
                            else sb = File.Exists(sf) ? File.ReadAllBytes(sf) : new byte[0];
                            c.Response.ContentType = "application/json; charset=utf-8";
                            c.Response.ContentLength64 = sb.Length;
                            c.Response.OutputStream.Write(sb, 0, sb.Length);
                            c.Response.Close(); continue;
                        }
                        c.Response.ContentType = "text/html; charset=utf-8";
                        c.Response.ContentLength64 = data.Length;
                        c.Response.OutputStream.Write(data, 0, data.Length);
                        c.Response.Close();
                    } catch { }
                }
            });
            th.IsBackground = true; th.Start();
        }
        else url = new Uri(html).AbsoluteUri;
        foreach (string b in browsers)
        {
            if (!File.Exists(b)) continue;
            string args = "--app=\"" + url + "\" --user-data-dir=\"" + Path.Combine(dir, "profiel") + "\""
                        + " --start-fullscreen --no-first-run --no-default-browser-check --disable-features=Translate";
            var p = Process.Start(b, args);
            if (hl != null && p != null) p.WaitForExit();
            return;
        }
        MessageBox.Show("Geen Chrome of Edge gevonden. Het spel wordt in je standaardbrowser geopend.", "Grand Theft Ardougne");
        Process.Start(html);
    }
}
