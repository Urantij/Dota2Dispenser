namespace Dota2Dispenser.Utils;

public static class FunnyFile
{
    public static async Task OverwriteAllTextAsync(string path, string content,
        CancellationToken cancellationToken = default)
    {
        string tempPath = path + ".tmp";

        await File.WriteAllTextAsync(tempPath, content, cancellationToken);

        File.Move(tempPath, path, overwrite: true);
    }
}