// Multiplayer-server: serveert index.html op / en relayt spelerposities via WebSocket op /ws.
// Bouwen: .\build-server.ps1   Starten: server\GTAServer.exe [poort]
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Server {
  static ConcurrentDictionary<int, WebSocket> clients = new ConcurrentDictionary<int, WebSocket>();
  static ConcurrentDictionary<int, string> roomOf = new ConcurrentDictionary<int, string>();
  static System.Collections.Generic.Dictionary<string, System.Collections.Generic.HashSet<int>> rooms = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.HashSet<int>>();
  static int nextId = 1;
  static string html;

  static void Main(string[] a) {
    int port = a.Length > 0 ? int.Parse(a[0]) : 8080;
    string dir = AppDomain.CurrentDomain.BaseDirectory;
    string f = Path.Combine(dir, "..", "index.html");
    if (!File.Exists(f)) f = Path.Combine(dir, "index.html");
    html = File.Exists(f) ? File.ReadAllText(f, Encoding.UTF8) : "index.html niet gevonden";
    var l = new HttpListener();
    string pre = "http://+:" + port + "/";
    try { l.Prefixes.Add(pre); l.Start(); }
    catch { l = new HttpListener(); pre = "http://localhost:" + port + "/"; l.Prefixes.Add(pre); l.Start();
      Console.WriteLine("Geen admin-rechten: alleen bereikbaar op deze computer. Start als administrator voor LAN/internet."); }
    Console.WriteLine("Server draait op " + pre + "  (open dit adres in de browser)");
    while (true) { var c = l.GetContext(); Task.Run(() => Handle(c)); }
  }

  static async Task Handle(HttpListenerContext c) {
    try {
      if (c.Request.IsWebSocketRequest) { await Socket(c); return; }
      var b = Encoding.UTF8.GetBytes(html);
      c.Response.ContentType = "text/html; charset=utf-8";
      c.Response.OutputStream.Write(b, 0, b.Length);
      c.Response.Close();
    } catch { try { c.Response.Abort(); } catch { } }
  }

  static async Task Socket(HttpListenerContext c) {
    string room = (c.Request.QueryString["room"] ?? "").Trim().ToLowerInvariant();
    string mode = c.Request.QueryString["mode"] ?? "join";
    var ctx = await c.AcceptWebSocketAsync(null);
    var ws = ctx.WebSocket; int id = nextId++;
    string err = null;
    lock (rooms) {
      bool exists = rooms.ContainsKey(room);
      if (room.Length == 0) err = "Geef een room-naam op.";
      else if (mode == "create" && exists) err = "Room '" + room + "' bestaat al.";
      else if (mode != "create" && !exists) err = "Room '" + room + "' bestaat niet.";
      else { if (!exists) rooms[room] = new System.Collections.Generic.HashSet<int>(); rooms[room].Add(id); }
    }
    if (err != null) {
      await Send(ws, "{\"t\":\"err\",\"m\":\"" + err.Replace("\"", "") + "\"}");
      try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None); } catch { }
      return;
    }
    clients[id] = ws; roomOf[id] = room;
    Console.WriteLine("Speler " + id + " in room '" + room + "' (" + clients.Count + " online)");
    await Send(ws, "{\"t\":\"hi\",\"id\":" + id + "}");
    var buf = new byte[4096];
    try {
      while (ws.State == WebSocketState.Open) {
        var ms = new MemoryStream(); WebSocketReceiveResult r;
        do { r = await ws.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None); ms.Write(buf, 0, r.Count); } while (!r.EndOfMessage);
        if (r.MessageType == WebSocketMessageType.Close) break;
        string m = Encoding.UTF8.GetString(ms.ToArray());
        // stempel de afzender: {"id":N,...}
        if (m.StartsWith("{")) await Broadcast("{\"id\":" + id + "," + m.Substring(1), id);
      }
    } catch { }
    await Broadcast("{\"id\":" + id + ",\"t\":\"bye\"}", id);
    WebSocket x; clients.TryRemove(id, out x); string rr; roomOf.TryRemove(id, out rr);
    lock (rooms) { rooms[room].Remove(id); if (rooms[room].Count == 0) rooms.Remove(room); }
    Console.WriteLine("Speler " + id + " weg uit '" + room + "'");
    try { ws.Dispose(); } catch { }
  }

  static async Task Broadcast(string m, int except) {
    string r; if (!roomOf.TryGetValue(except, out r)) return;
    foreach (var kv in clients) { string r2; if (kv.Key != except && roomOf.TryGetValue(kv.Key, out r2) && r2 == r) await Send(kv.Value, m); }
  }
  static async Task Send(WebSocket w, string m) {
    try { if (w.State == WebSocketState.Open) await w.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(m)), WebSocketMessageType.Text, true, CancellationToken.None); } catch { }
  }
}
