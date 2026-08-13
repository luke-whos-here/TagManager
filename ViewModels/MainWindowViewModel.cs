using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TagManager.Models;
using TagManager.Services;

namespace TagManager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IDatasetService _dataset;
    private readonly IFolderPicker _folderPicker;

    // True while the editor is populated from disk, so a programmatic
    // EditorText change isn't mistaken for a user edit (dirty flag).
    private bool _isLoadingEntry;

    public MainWindowViewModel(IDatasetService dataset, IFolderPicker folderPicker)
    {
        _dataset = dataset;
        _folderPicker = folderPicker;
    }

    public ObservableCollection<DatasetEntry> Entries { get; } = new();
    public ObservableCollection<TagStat> TagStats { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string? _currentDirectory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private DatasetEntry? _selectedEntry;

    [ObservableProperty]
    private Bitmap? _currentImage;

    [ObservableProperty]
    private bool _isImageMissing;

    [ObservableProperty]
    private string _imageMessage = string.Empty;

    [ObservableProperty]
    private string _editorText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    private bool _isDirty;

    public string WindowTitle =>
        SelectedEntry is null
            ? "Dataset Tag Manager"
            : $"Dataset Tag Manager \u2014 {SelectedEntry.BaseName}{(IsDirty ? " *" : string.Empty)}";

    [RelayCommand]
    private async Task OpenFolderAsync()
    {
        var path = await _folderPicker.PickFolderAsync();
        if (path is not null)
            LoadDirectory(path);
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (SelectedEntry is null || CurrentDirectory is null)
            return;

        var writtenPath = _dataset.SaveText(SelectedEntry, CurrentDirectory, EditorText);

        // An image-only entry has just gained its paired text file.
        if (SelectedEntry.TextPath is null)
            SelectedEntry.TextPath = writtenPath;

        IsDirty = false;
        RefreshStats();   // counts changed
    }

    private bool CanSave => SelectedEntry is not null && CurrentDirectory is not null;

    partial void OnSelectedEntryChanged(DatasetEntry? value) => LoadEntry(value);

    partial void OnEditorTextChanged(string value)
    {
        if (!_isLoadingEntry)
            IsDirty = true;
    }

    private void LoadDirectory(string path)
    {
        CurrentDirectory = path;
        SelectedEntry = null;

        Entries.Clear();
        foreach (var entry in _dataset.LoadDirectory(path))
            Entries.Add(entry);

        RefreshStats();
    }

    private void LoadEntry(DatasetEntry? entry)
    {
        _isLoadingEntry = true;
        try
        {
            CurrentImage?.Dispose();   // release the previous decode; large images leak otherwise
            CurrentImage = null;
            IsImageMissing = false;
            ImageMessage = string.Empty;

            if (entry?.ImagePath is { } imagePath)
            {
                try
                {
                    // For very large source images, Bitmap.DecodeToWidth(...) keeps memory sane.
                    CurrentImage = new Bitmap(imagePath);
                }
                catch
                {
                    IsImageMissing = true;
                    ImageMessage = "The image file could not be displayed.";
                }
            }
            else if (entry is not null)
            {
                // Text-only entry: the spec's "error on the image panel" case.
                IsImageMissing = true;
                ImageMessage = "This entry has a text file but no matching image.";
            }

            EditorText = entry?.TextPath is { } textPath ? SafeRead(textPath) : string.Empty;
            IsDirty = false;
        }
        finally
        {
            _isLoadingEntry = false;
        }
    }

    private void RefreshStats()
    {
        TagStats.Clear();
        if (CurrentDirectory is null)
            return;

        // For very large datasets, move this onto Task.Run and marshal back.
        foreach (var stat in _dataset.ComputeTagStats(CurrentDirectory))
            TagStats.Add(stat);
    }

    private string SafeRead(string path)
    {
        try { return _dataset.ReadText(path); }
        catch { return string.Empty; }
    }
}
