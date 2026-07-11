using System.Diagnostics;

namespace SosyalMedyaIndirici;

internal class Program
{
    private static readonly string DownloadsFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

    private static async Task Main()
    {
        Directory.CreateDirectory(DownloadsFolder);

        Console.WriteLine("Link Enter ");

        while (true)
        {
            Console.Write("> ");
            string? url = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(url))
                break;

            await DownloadAsync(url);
        }
    }

    private static async Task DownloadAsync(string url)
    {
        string outputTemplate = Path.Combine(DownloadsFolder, "%(title).80s.%(ext)s");

        var psi = new ProcessStartInfo
        {
            FileName = "yt-dlp",
            UseShellExecute = false,
        };

        psi.ArgumentList.Add(url);
        psi.ArgumentList.Add("-o");
        psi.ArgumentList.Add(outputTemplate);
        psi.ArgumentList.Add("--no-playlist");
        psi.ArgumentList.Add("--merge-output-format");
        psi.ArgumentList.Add("mp4");
        psi.ArgumentList.Add("-f");
        psi.ArgumentList.Add("bestvideo*+bestaudio/best");

        using var process = Process.Start(psi);
        if (process != null)
            await process.WaitForExitAsync();

        Console.WriteLine("Downloaded\n");
    }
}