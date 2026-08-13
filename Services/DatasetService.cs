using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TagManager.Models;

namespace TagManager.Services;

public sealed class DatasetService : IDatasetService
{
    private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg" };
    private const string TextExtension = ".txt";

    public IReadOnlyList<DatasetEntry> LoadDirectory(string directoryPath)
    {
        var images = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var texts  = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateFiles(directoryPath))
        {
            var ext      = Path.GetExtension(file).ToLowerInvariant();
            var baseName = Path.GetFileNameWithoutExtension(file);

            if (ImageExtensions.Contains(ext))
                images[baseName] = file;   // if 01.jpg and 01.png both exist, last wins
            else if (ext == TextExtension)
                texts[baseName] = file;
        }

        // One entry per base name; presence/absence of each side yields the pairing state.
        return images.Keys
            .Union(texts.Keys, StringComparer.OrdinalIgnoreCase)
            .Select(name => new DatasetEntry(
                name,
                images.GetValueOrDefault(name),
                texts.GetValueOrDefault(name)))
            .OrderBy(e => e.BaseName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public string ReadText(string textPath) => File.ReadAllText(textPath);

    public string SaveText(DatasetEntry entry, string directoryPath, string content)
    {
        var targetPath = entry.TextPath
            ?? Path.Combine(directoryPath, entry.BaseName + TextExtension);

        File.WriteAllText(targetPath, content);
        return targetPath;
    }

    public IReadOnlyList<TagStat> ComputeTagStats(string directoryPath)
    {
        // OrdinalIgnoreCase merges "Cat" and "cat"; the first-seen casing is kept as the key.
        // Drop this comparer if you want case-sensitive tag counts.
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateFiles(directoryPath, "*" + TextExtension))
        {
            string content;
            try { content = File.ReadAllText(file); }
            catch (IOException) { continue; }

            foreach (var raw in content.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var tag = raw.Trim();
                if (tag.Length == 0) continue;
                counts[tag] = counts.GetValueOrDefault(tag) + 1;
            }
        }

        return counts
            .Select(kvp => new TagStat(kvp.Key, kvp.Value))
            .OrderByDescending(t => t.Count)
            .ThenBy(t => t.Tag, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
