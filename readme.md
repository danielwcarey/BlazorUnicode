## Blazor Unicode - .NET 11 WebAssembly + Progressive Web Application

This is a PWA convergence of my C# code snippets built over the years to work with Unicode and Unicode fonts. The original code is based on several [LINQPad](https://www.linqpad.net/) C# snippets. This application uses [Microsoft's own (excellent) Cascadia Code font](https://github.com/microsoft/cascadia-code) for both the user interface and the rendering of code points.

You can try this application from here:  [Azure Static Apps](https://green-water-0d096c610.azurestaticapps.net)

Some of the things I find myself doing frequently is:

* Looking for the Unicode values for box elements.

* Looking to see if there is something in the font I can use (name searches).

* Given a page that has a character, just learning more about that (uni)code point.

* Just browsing all the effort put into a font.

### Features

* A redesigned character explorer with light and dark themes, responsive navigation, and a collapsible sidebar.
* Filterable navigation for 15 collections and their individual tables, including arrows, boxes, languages, ancient alphabets, mathematics, music, games, and emoticons.
* Responsive character cards in code-point order, with custom ranges starting at a hexadecimal code point and spanning one to eight 16-character blocks, and optional Unicode names.
* Search by character name or a pasted character, with an adjustable maximum result count.
* The interface opens while Unicode data downloads and prepares in the background, with download progress shown; search becomes available when it is ready.
* Select a character to view its name, alternative name, code point, and decimal HTML entity in a details panel. Close the panel with its close button or Escape.
* Copy characters and decimal entities to the clipboard, with confirmation feedback.
* Progressive Web App support with offline browsing after the first successful online load and service-worker activation, including the Unicode database.
* .NET 11 throughout the solution, standalone WASM publishing, ASP.NET Core/Kestrel container hosting, and .NET Aspire orchestration.

### Prerequisites

* The .NET SDK selected by [global.json](global.json), currently **11.0.101**, for local builds and publishing.
* The WebAssembly build tools workload (`dotnet workload install wasm-tools`) for publishing.
* PowerShell for the scripts; PowerShell 7 (`pwsh`) is used in CI.
* Docker Desktop with Linux containers for container builds and runs. Both Dockerfiles use .NET 11 SDK and ASP.NET Core runtime images.

### Run locally with .NET Aspire

Start the AppHost from the repository root:

```powershell
dotnet run --project src\BlazorUnicode.AppHost\BlazorUnicode.AppHost.csproj
```

Open the Aspire dashboard URL shown in the console, then follow the `blazorunicode-server` endpoint to the app.

To run just the ASP.NET Core host:

```powershell
dotnet run --project src\BlazorUnicodeServer\BlazorUnicodeServer.csproj
```

### Running locally using docker

1. Build the container using:

```powershell
.\build.ps1
```

2. Run a temporary image using:
 
```powershell
.\run.ps1
```

The app is available at <http://localhost:8080>. Alternatively, run the image directly:

```powershell
docker run --rm --name blazorunicode -p 8080:8080 blazorunicode
```

### Publish standalone WebAssembly

```powershell
.\publish-wasm.ps1
```

The script cleans the generated [wasm](wasm) directory, then publishes the client in Release mode for `net11.0`. Deploy the contents of [wasm/wwwroot](wasm/wwwroot) to a static host with SPA fallback to `index.html`; no .NET runtime is required on that static host. Do not place hand-written files in the generated output directory.

The Azure Static Web Apps workflow installs the SDK from [global.json](global.json) and the WebAssembly build tools, runs this script, and uploads the prepublished assets rather than relying on the deployment action to choose a .NET version.

The client uses JavaScript-based WebAssembly exception handling for compatibility with browsers that cannot run .NET 11's native exception handling, including Edge's enhanced-security interpreter. This compatibility setting may reduce performance. See [dotnet/aspnetcore#70970](https://github.com/dotnet/aspnetcore/issues/70970).

### Host WebAssembly using .NET instead of nginx

```powershell
.\build.ps1 -Wasm
docker run --rm --name blazorunicode-wasm -p 8080:8080 blazorunicode-wasm
```

[Dockerfile.wasm](Dockerfile.wasm) reuses the existing ASP.NET Core/Kestrel host to serve the WASM client, framework files, and SPA routes on port **8080**. The application still executes in WebAssembly in the browser; the container does not use nginx. Both container variants run as the .NET image's non-root application user. Configure external HTTP health probes when deploying.

Both build and publish scripts can be invoked from another working directory using their absolute paths and fail explicitly if Docker or publishing fails.

To build all projects, including Aspire:

```powershell
dotnet build .\BlazorUnicode.slnx -c Release
```


Here are some useful links and tools:

* [Microsoft Cascadia Code font]( https://github.com/microsoft/cascadia-code )

* [LINQPad]( https://www.linqpad.net/ )
 
* [High-Logic FontCreator]( https://www.high-logic.com/font-editor/fontcreator )

* [High-Logic MainType]( https://www.high-logic.com/font-manager/maintype )

* [Unicode]( https://home.unicode.org/ )

* [Unicode Data]( https://www.unicode.org/Public/16.0.0/ucd/ )

* [Unicode Data File Format]( https://www.unicode.org/L2/L1999/UnicodeData.html )

* [Unicode Technical Site]( https://unicode.org/main.html )


## Screenshots
Fresh screenshots of the .NET 11 WASM application hosted by ASP.NET Core:

### Overview and collections
![Dark-theme overview with collection cards and filterable navigation](docs/Image1.png)

### Browsing arrows
![Arrows collection with Unicode names and code points](docs/Image2.png)

### Custom table starting at U+2500
![Custom box-drawing character table starting at U+2500](docs/Image3.png)

### Search for 'angle'
![Unicode name search results for angle](docs/Image4.png)

### Map symbols
![Map symbols collection](docs/Image5.png)

### Emoticons
![Emoticons collection](docs/Image6.png)

### Character details and clipboard controls
![Selected U+2500 character with its name and copyable decimal entity](docs/Image7.png)

### Light theme and collection filtering
![Light-theme overview with navigation filtered to music](docs/Image8.png)
