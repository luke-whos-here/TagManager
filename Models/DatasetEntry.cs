using CommunityToolkit.Mvvm.ComponentModel;

namespace TagManager.Models;

/// <summary>
/// One dataset item keyed by base filename. Either path may be null:
/// an image with no tags, or tags with no image.
/// </summary>
public partial class DatasetEntry : ObservableObject
{
    public DatasetEntry(string baseName, string? imagePath, string? textPath)
    {
        BaseName = baseName;
        _imagePath = imagePath;
        _textPath = textPath;
    }

    public string BaseName { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasImage))]
    [NotifyPropertyChangedFor(nameof(StatusMarker))]
    private string? _imagePath;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasText))]
    [NotifyPropertyChangedFor(nameof(StatusMarker))]
    private string? _textPath;

    public bool HasImage => ImagePath is not null;
    public bool HasText => TextPath is not null;

    // Small cue in the nav list so orphans are visible at a glance.
    public string StatusMarker => (HasImage, HasText) switch
    {
        (true, true)  => "IMG+TXT",
        (true, false) => "IMG",
        (false, true) => "TXT",
        _             => "?"
    };
}