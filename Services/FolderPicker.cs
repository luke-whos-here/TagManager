using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace TagManager.Services;

/// <summary>
/// Wraps StorageProvider, which needs a TopLevel (the Window).
/// Kept behind an interface so the view model stays UI-agnostic and testable.
/// </summary>
public sealed class FolderPicker : IFolderPicker
{
    private readonly Window _owner;

    public FolderPicker(Window owner) => _owner = owner;

    public async Task<string?> PickFolderAsync()
    {
        var folders = await _owner.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Select a dataset folder",
                AllowMultiple = false
            });

        return folders.Count == 0 ? null : folders[0].TryGetLocalPath();
    }
}