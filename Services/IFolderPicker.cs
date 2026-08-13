using System.Threading.Tasks;

namespace TagManager.Services;

public interface IFolderPicker
{
    Task<string?> PickFolderAsync();
}