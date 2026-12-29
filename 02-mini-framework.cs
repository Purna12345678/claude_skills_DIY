#:property PublishAot=false
// ^ File-based apps are set up for Native AOT by default, which switches off
//   reflection-based JSON. Our mini-framework relies on reflection, so we opt out.

// =====================================================================
//  MINI-FRAMEWORK: a tiny ASP.NET Core in one file
//  Companion to 02-problems-aspnetcore-solves.md
//
//  Run:   dotnet run 02-mini-framework.cs        (needs the .NET 10+ SDK)
//  Open:  http://localhost:5055
//  Stop:  Ctrl+C
//
//  There is no ASP.NET Core here. Only HttpListener (raw HTTP from the
//  base library) plus the five ideas every web framework is built from:
//    1. DI container   2. Middleware   3. Router   4. Binding   5. Results
// =====================================================================

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;

// ---------------------------------------------------------------------
// THE APP: this is all an application developer would write.
// Compare it with a real Minimal API Program.cs. It is almost the same.
// ---------------------------------------------------------------------
var services = new MiniServices();
services.AddSingleton<TodoStore, TodoStore>();      // one for the whole app
services.AddScoped<RequestInfo, RequestInfo>();     // one per request
services.AddTransient<IGreeter, FriendlyGreeter>(); // a new one every time

var app = new MiniApp(services);

// Middleware: order matters! Exercise: move error handling below logging.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (BadRequestException ex)
    {
        await Results.Json(new { title = "Bad request", detail = ex.Message }, 400).ExecuteAsync(ctx);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  !! {ex.GetType().Name}: {ex.Message}");   // details go to the log...
        await Results.Json(new { title = "Server error" }, 500).ExecuteAsync(ctx); // ...not to the client
    }
});

app.Use(async (ctx, next) =>
{
    var timer = Stopwatch.StartNew();
    try { await next(); }
    finally
    {
        Console.WriteLine($"{ctx.Request.HttpMethod} {ctx.Request.Url!.AbsolutePath} took {timer.ElapsedMilliseconds} ms");
    }
});

app.MapGet("/", (TodoStore store) => Results.Html(Page.Render(store.All())));
app.MapGet("/hello/{name}", (string name, IGreeter greeter) => greeter.Greet(name));
app.MapGet("/whoami", (RequestInfo a, RequestInfo b) => new { a.Id, sameInstance = ReferenceEquals(a, b) });
app.MapGet("/boom", IResult () => throw new InvalidOperationException("secret connection string"));

app.MapGet("/api/todos", (TodoStore store) => store.All());
app.MapGet("/api/todos/{id}", (int id, TodoStore store) =>
    store.Find(id) is { } todo ? Results.Json(todo) : Results.NotFound());
app.MapPost("/api/todos", (NewTodo body, TodoStore store) =>
    string.IsNullOrWhiteSpace(body.Text)
        ? Results.Json(new { title = "Text is required" }, 400)
        : Results.Json(store.Add(body.Text), 201));
app.MapPost("/api/todos/{id}/toggle", (int id, TodoStore store) =>
    store.Toggle(id) ? Results.NoContent() : Results.NotFound());
app.MapDelete("/api/todos/{id}", (int id, TodoStore store) =>
    store.Remove(id) ? Results.NoContent() : Results.NotFound());

await app.RunAsync("http://localhost:5055/");

// ---------------------------------------------------------------------
// APP TYPES
// ---------------------------------------------------------------------
record Todo(int Id, string Text, bool Done);
record NewTodo(string Text);

class RequestInfo { public Guid Id { get; } = Guid.NewGuid(); }

interface IGreeter { string Greet(string name); }

// Constructor injection: the container notices it needs a TodoStore and supplies it.
class FriendlyGreeter(TodoStore store) : IGreeter
{
    public string Greet(string name) => $"Hello {name}, there are {store.All().Count} todos.";
}

// A singleton is shared by all requests at once, so it must be thread-safe.
class TodoStore
{
    private readonly ConcurrentDictionary<int, Todo> _todos = new();
    private int _nextId;

    public TodoStore()
    {
        Add("Learn what a framework does");
        Add("Read this file top to bottom");
    }

    public IReadOnlyList<Todo> All() => [.. _todos.Values.OrderBy(t => t.Id)];
    public Todo? Find(int id) => _todos.GetValueOrDefault(id);
    public bool Remove(int id) => _todos.TryRemove(id, out _);

    public Todo Add(string text)
    {
        var todo = new Todo(Interlocked.Increment(ref _nextId), text, Done: false);
        _todos[todo.Id] = todo;
        return todo;
    }

    public bool Toggle(int id)
    {
        while (_todos.TryGetValue(id, out var old))
            if (_todos.TryUpdate(id, old with { Done = !old.Done }, old)) return true;
        return false;
    }
}

// ---------------------------------------------------------------------
// 1. DI CONTAINER
//    Real equivalent: builder.Services (IServiceCollection/IServiceProvider)
// ---------------------------------------------------------------------
enum Lifetime { Singleton, Scoped, Transient }

class MiniServices
{
    private readonly Dictionary<Type, (Type Impl, Lifetime Life)> _map = [];
    private readonly Dictionary<Type, object> _singletons = [];
    private readonly Lock _gate = new();

    public void AddSingleton<TService, TImpl>() where TImpl : TService => _map[typeof(TService)] = (typeof(TImpl), Lifetime.Singleton);
    public void AddScoped<TService, TImpl>() where TImpl : TService => _map[typeof(TService)] = (typeof(TImpl), Lifetime.Scoped);
    public void AddTransient<TService, TImpl>() where TImpl : TService => _map[typeof(TService)] = (typeof(TImpl), Lifetime.Transient);

    public bool Knows(Type type) => _map.ContainsKey(type);

    // "scope" is just a dictionary that lives as long as one request.
    // Missing on purpose: disposal, cycle detection, captive-dependency checks.
    public object Resolve(Type type, Dictionary<Type, object> scope)
    {
        if (!_map.TryGetValue(type, out var entry))
            throw new InvalidOperationException($"No service registered for {type.Name}");

        switch (entry.Life)
        {
            case Lifetime.Singleton:
                lock (_gate)
                {
                    if (!_singletons.TryGetValue(type, out var single))
                        _singletons[type] = single = Create(entry.Impl, scope);
                    return single;
                }
            case Lifetime.Scoped:
                if (!scope.TryGetValue(type, out var scoped))
                    scope[type] = scoped = Create(entry.Impl, scope);
                return scoped;
            default:
                return Create(entry.Impl, scope);
        }
    }

    // Look at the constructor, resolve every parameter (recursively), call it.
    private object Create(Type impl, Dictionary<Type, object> scope)
    {
        var ctor = impl.GetConstructors().Single();
        var args = ctor.GetParameters().Select(p => Resolve(p.ParameterType, scope)).ToArray();
        return ctor.Invoke(args);
    }
}

// ---------------------------------------------------------------------
// 2 + 3 + 4. MIDDLEWARE, ROUTER, BINDING
//    Real equivalent: WebApplication
// ---------------------------------------------------------------------
class MiniContext(HttpListenerContext raw)
{
    public HttpListenerRequest Request => raw.Request;
    public HttpListenerResponse Response => raw.Response;
    public Dictionary<Type, object> Scope { get; } = [];
}

class BadRequestException(string message) : Exception(message);

class MiniApp(MiniServices services)
{
    private readonly List<Func<MiniContext, Func<Task>, Task>> _middleware = [];
    private readonly List<(string Method, string[] Segments, Delegate Handler)> _routes = [];

    public void Use(Func<MiniContext, Func<Task>, Task> middleware) => _middleware.Add(middleware);
    public void MapGet(string pattern, Delegate handler) => Map("GET", pattern, handler);
    public void MapPost(string pattern, Delegate handler) => Map("POST", pattern, handler);
    public void MapDelete(string pattern, Delegate handler) => Map("DELETE", pattern, handler);

    private void Map(string method, string pattern, Delegate handler) =>
        _routes.Add((method, Split(pattern), handler));

    private static string[] Split(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    public async Task RunAsync(string url)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add(url);
        listener.Start();
        Console.WriteLine($"Listening on {url}  (Ctrl+C to stop)");

        while (true)
        {
            var raw = await listener.GetContextAsync();
            _ = Task.Run(() => HandleAsync(new MiniContext(raw))); // don't make other users wait
        }
    }

    private async Task HandleAsync(MiniContext ctx)
    {
        try { await RunPipeline(ctx, 0); }
        catch (Exception ex) { Console.WriteLine($"Unhandled: {ex.Message}"); }
        finally { try { ctx.Response.Close(); } catch { /* client went away */ } }
    }

    // THE PIPELINE: each middleware receives "next", which runs everything after it.
    private Task RunPipeline(MiniContext ctx, int index) =>
        index < _middleware.Count
            ? _middleware[index](ctx, () => RunPipeline(ctx, index + 1))
            : RouteAsync(ctx);

    // THE ROUTER: compare the URL with each pattern, segment by segment.
    private async Task RouteAsync(MiniContext ctx)
    {
        var path = Split(ctx.Request.Url!.AbsolutePath);
        var pathExists = false;

        foreach (var route in _routes)
        {
            if (!TryMatch(route.Segments, path, out var values)) continue;
            pathExists = true;
            if (route.Method != ctx.Request.HttpMethod) continue;

            var args = await BindAsync(route.Handler.Method.GetParameters(), values, ctx);
            object? result;
            try { result = route.Handler.DynamicInvoke(args); }
            catch (TargetInvocationException ex) when (ex.InnerException is not null)
            {
                throw ex.InnerException; // unwrap the reflection wrapper
            }

            var response = result switch
            {
                IResult r => r,
                string text => Results.Text(text),
                _ => Results.Json(result)
            };
            await response.ExecuteAsync(ctx);
            return;
        }

        await (pathExists ? Results.Status(405) : Results.NotFound()).ExecuteAsync(ctx);
    }

    private static bool TryMatch(string[] pattern, string[] path, out Dictionary<string, string> values)
    {
        values = [];
        if (pattern.Length != path.Length) return false;
        for (var i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] is ['{', .. var name, '}']) values[name] = Uri.UnescapeDataString(path[i]);
            else if (!pattern[i].Equals(path[i], StringComparison.OrdinalIgnoreCase)) return false;
        }
        return true;
    }

    // BINDING: for each handler parameter, decide where its value comes from.
    //   in the route? -> convert the text.  a service? -> ask DI.  otherwise -> JSON body.
    private async Task<object?[]> BindAsync(ParameterInfo[] parameters, Dictionary<string, string> route, MiniContext ctx)
    {
        var args = new object?[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            var p = parameters[i];
            if (route.TryGetValue(p.Name!, out var text))
            {
                try { args[i] = Convert.ChangeType(text, p.ParameterType); }
                catch (Exception ex) when (ex is FormatException or OverflowException)
                {
                    throw new BadRequestException($"'{text}' is not a valid {p.ParameterType.Name} for '{p.Name}'");
                }
            }
            else if (services.Knows(p.ParameterType))
            {
                args[i] = services.Resolve(p.ParameterType, ctx.Scope);
            }
            else
            {
                try
                {
                    args[i] = await JsonSerializer.DeserializeAsync(ctx.Request.InputStream, p.ParameterType, JsonSerializerOptions.Web)
                              ?? throw new BadRequestException("A JSON body is required");
                }
                catch (JsonException) { throw new BadRequestException("The body is not valid JSON"); }
            }
        }
        return args;
    }
}

// ---------------------------------------------------------------------
// 5. RESULTS: turning a C# value into an HTTP response
//    Real equivalent: Results / TypedResults
// ---------------------------------------------------------------------
interface IResult { Task ExecuteAsync(MiniContext ctx); }

record ContentResult(int StatusCode, string? ContentType, string Body) : IResult
{
    public async Task ExecuteAsync(MiniContext ctx)
    {
        ctx.Response.StatusCode = StatusCode;
        if (ContentType is null) return;
        var bytes = Encoding.UTF8.GetBytes(Body);
        ctx.Response.ContentType = ContentType;
        ctx.Response.ContentLength64 = bytes.Length;
        await ctx.Response.OutputStream.WriteAsync(bytes);
    }
}

static class Results
{
    public static IResult Json(object? value, int status = 200) =>
        new ContentResult(status, "application/json; charset=utf-8", JsonSerializer.Serialize(value, JsonSerializerOptions.Web));
    public static IResult Html(string html) => new ContentResult(200, "text/html; charset=utf-8", html);
    public static IResult Text(string text) => new ContentResult(200, "text/plain; charset=utf-8", text);
    public static IResult Status(int code) => new ContentResult(code, null, "");
    public static IResult NotFound() => Status(404);
    public static IResult NoContent() => Status(204);
}

// ---------------------------------------------------------------------
// A PAGE: HTML built on the server, with output escaping.
//    Real equivalent: a Razor view, where @value is escaped for you.
// ---------------------------------------------------------------------
static class Page
{
    // Exercise: return "s" unchanged, add the todo  <img src=x onerror=alert('hacked')>
    // and reload. That is an XSS attack.
    private static string Esc(string s) => WebUtility.HtmlEncode(s);

    public static string Render(IReadOnlyList<Todo> todos)
    {
        var items = string.Concat(todos.Select(t => $"""
            <li class="{(t.Done ? "done" : "")}">
              <button onclick="send('POST', '/api/todos/{t.Id}/toggle')">{(t.Done ? "undo" : "done")}</button>
              <span>{Esc(t.Text)}</span>
              <button onclick="send('DELETE', '/api/todos/{t.Id}')">delete</button>
            </li>
            """));

        return $$"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>({{todos.Count(t => !t.Done)}}) Mini-Framework Todos</title>
              <style>
                body { font-family: system-ui, sans-serif; max-width: 560px; margin: 40px auto; padding: 0 16px; }
                ul { list-style: none; padding: 0; } li { display: flex; gap: 8px; padding: 6px 0; }
                li span { flex: 1; } .done span { text-decoration: line-through; color: #777; }
              </style>
            </head>
            <body>
              <h1>Mini-Framework Todo</h1>
              <form onsubmit="event.preventDefault(); send('POST', '/api/todos', { text: this.text.value })">
                <input name="text" aria-label="New todo" placeholder="What needs doing?"> <button>Add</button>
              </form>
              <ul>{{items}}</ul>
              <p>Try: <a href="/hello/Ada">/hello/Ada</a> · <a href="/whoami">/whoami</a> ·
                 <a href="/api/todos">/api/todos</a> · <a href="/api/todos/abc">/api/todos/abc</a> · <a href="/boom">/boom</a></p>
              <script>
                async function send(method, url, body) {
                  await fetch(url, { method, body: body && JSON.stringify(body) });
                  location.reload();
                }
              </script>
            </body>
            </html>
            """;
    }
}
