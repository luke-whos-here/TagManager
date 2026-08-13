using System.Collections.Generic;
using TagManager.Models;

namespace TagManager.Services;

public interface IDatasetService
{
    IReadOnlyList<DatasetEntry> LoadDirectory(string directoryPath);
    string ReadText(string textPath);

    /// <summary>Writes <paramref name="content"/> for the entry, creating the
    /// .txt if the entry had none. Returns the path written.</summary>
    string SaveText(DatasetEntry entry, string directoryPath, string content);

    IReadOnlyList<TagStat> ComputeTagStats(string directoryPath);
}