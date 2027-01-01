using System.Diagnostics;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace BlazorUnicode.Models;

public class UnicodeCharacterDatabase
{
    public UnicodeCharacterDatabase(HttpClient client)
    {
        _client = client;
    }

    private Dictionary<long, UnicodeCharacter> _data = new();

    private readonly HttpClient _client;

    public bool IsLoaded { get; private set; }

    public UnicodeCharacter this[long index]
    {
        get
        {
            if (!_data.TryGetValue(index, out var item)) return UnicodeCharacter.Empty;
            return item;
        }
    }

    public IEnumerable<UnicodeCharacter> List => _data.Values;

    public async Task LoadDataAsync(Action<int> onProgress, Action onDownloaded)
    {
        if (IsLoaded) return;

        var sizeText = typeof(UnicodeCharacterDatabase).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "UnicodeDataSize").Value;
        var expectedSize = long.Parse(sizeText!, System.Globalization.CultureInfo.InvariantCulture);
        if (expectedSize <= 0) throw new InvalidDataException("The Unicode database size is invalid.");

        using var request = new HttpRequestMessage(HttpMethod.Get, "data/UnicodeData.txt");
        request.SetBrowserResponseStreamingEnabled(true);
        using var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var data = new MemoryStream();
        var buffer = new byte[32 * 1024];
        var timer = Stopwatch.StartNew();
        var lastProgress = 0;
        int count;
        while ((count = await stream.ReadAsync(buffer)) > 0)
        {
            await data.WriteAsync(buffer.AsMemory(0, count));
            var progress = (int)Math.Min(99, data.Length * 100 / expectedSize);
            if (progress > lastProgress)
            {
                lastProgress = progress;
                onProgress(progress);
            }
            if (timer.ElapsedMilliseconds >= 100)
            {
                await Task.Delay(1);
                timer.Restart();
            }
        }

        if (data.Length != expectedSize)
            throw new InvalidDataException("The downloaded Unicode database does not match the application.");

        onDownloaded();
        await Task.Delay(1);

        _data = await ImportBytesAsync(data.ToArray());
        IsLoaded = true;
    }

    private static async Task<Dictionary<long, UnicodeCharacter>> ImportBytesAsync(byte[] datasetBytes)
    {
        var data = new Dictionary<long, UnicodeCharacter>();
        using var reader = new StringReader(Encoding.ASCII.GetString(datasetBytes));
        var timer = Stopwatch.StartNew();
        while (reader.ReadLine() is { } row)
        {
            var fields = row.Split(new[] { ';' });
            if (fields.Length > 10 &&
                long.TryParse(fields[0].Trim(), System.Globalization.NumberStyles.HexNumber, null, out var codePoint))
            {
                var unicodeCharacter = new UnicodeCharacter()
                {
                    CodePoint = codePoint,
                    RangeName = fields[1],
                    Name = fields[10],
                };
                data.Add(unicodeCharacter.CodePoint, unicodeCharacter);
            }

            if (timer.ElapsedMilliseconds >= 25)
            {
                await Task.Delay(1);
                timer.Restart();
            }
        }

        if (data.Count == 0) throw new InvalidDataException("The Unicode database contains no valid entries.");
        return data;
    }
}
