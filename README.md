# TagManager

TagManager is a small desktop app for **captioning and tagging image datasets** to train
models for Stable Diffusion or other image AI technologies.

Training datasets are stored as paired image and text files with matching names, e.g.,
`01.png` holds the picture, `01.txt` holds the comma-separated tags that describe it.
Working with these paired files by hand is tedious: you open an image in one program,
a text file in another, and you have no easy way to see which tags you have already used.
TagManager puts all of it in one window: pick a folder, click through your images, type
the tags, and save.

This app runs on macOS and Windows.

---

## ⚠️ Please read before you start

**TagManager was built for one specific job: editing the `.txt` files containing the tags for
image files in a training dataset folder. Using it on any other kind of folder may cause errors,
confusing results, or unwanted changes to your files.**

Specifically, be aware that:

- **It writes to your folder.** Pressing **Save** creates or overwrites a `.txt` file.
  There is no undo and no backup copy.
- **It treats every `.txt` file in the folder as a tag file.** If you open a folder containing
  notes, scripts, logs, or any other text documents, their contents will be counted as "tags" in the
  statistics panel, and they can be overwritten.
- **It is not a photo editor or a file manager.** It never modifies, moves, renames, or deletes your
  image files, but it also cannot do those things for you.

Point it at a folder of images you intend to caption, and always keep a backup of your dataset.

---

## What you need

TagManager is distributed as source code, so you need the **.NET 10 SDK** installed to run it. It is
a free download from Microsoft and is the only thing you need to install.

1. Go to <https://dotnet.microsoft.com/download>
2. Download the **.NET 10 SDK** for your operating system. (Choose the Apple Silicon or Intel build
   on macOS. On Windows, the x64 build is right for almost everyone.)
3. Run the installer and accept the defaults.

Everything else the app needs is downloaded automatically the first time you start it.

## Setup

1. Put the TagManager folder anywhere you like — your Documents folder is fine. Keep all the files
   together, because the app will not run from a folder with pieces missing.
2. Start it using the appropriate launcher for your system, described below.

The first launch takes a minute or two while the app downloads its components and builds itself.
Later launches are much quicker. **An internet connection is required for the first launch only.**

## Running the app

**macOS** — double-click **`Run TagManager.command`** in Finder.

> The first time you open it, macOS may refuse to run a script downloaded from the internet. If that
> happens, right-click the file, choose **Open**, and confirm. If macOS says the file is not
> executable, open Terminal, type `chmod +x ` (with a trailing space), drag the file onto the
> Terminal window, and press Return.

**Windows** — double-click **`Run TagManager.cmd`** in File Explorer.

> Windows SmartScreen may show a "Windows protected your PC" notice for a script it has not seen
> before. Choose **More info → Run anyway** if you trust the copy you received.

**Any system, or if the launchers do not work** — open Terminal (macOS) or Command Prompt
(Windows), change directory to the TagManager folder, and run:

```
dotnet run
```

A console window opens alongside the app and displays progress messages. This is normal. Leave it
open, because closing it also closes TagManager.

## How your dataset folder should be arranged

TagManager expects a **single folder** containing your images, with each image's tags in a separate
text file of the same name. For example:

```
my-dataset/
├── 01.png
├── 01.txt
├── 02.jpg
├── 02.txt
├── portrait_a.jpeg
└── portrait_a.txt
```

- **Image formats supported:** `.png`, `.jpg`, `.jpeg`. Other formats (`.webp`, `.bmp`, `.gif`,
  `.tiff`) are ignored and will not appear in the list.
- **Tag files:** plain `.txt` files. If an image file does not have a matching text file, TagManager
  creates one the first time you save tags for it.
- **Pairing is by filename:** `cat_01.png` pairs with `cat_01.txt`. Capitalization does not matter.
  `Cat_01.txt` would also pair with `cat_01.txt`.
- **Subfolders are not searched.** Only files sitting at the top level of the open folder are loaded.
  If your dataset is split across subfolders, you must open each one in turn.

## Using the app

The window is divided into four areas.

**Toolbar (top).** The **Open Folder…** button opens your system's folder dialog. Pick your dataset
folder to load its contents.

**File list (left).** Every item in the folder, listed alphabetically by name. The gray label
on each row shows you whether that filename has an image, a text file, or both.

| Label | Meaning                                                            |
| --- |--------------------------------------------------------------------|
| `IMG+TXT` | A complete pair, image and tags.                                   |
| `IMG` | An image with no tags yet. These are the ones still to do.         |
| `TXT` | A text file with no matching image, probably a typo in a filename. |

Click any row to open the entry.

**Image (center top).** The selected image, scaled to fit. If the entry is a `TXT` file with no
image, or if an image exists but cannot be loaded, the panel displays a message to alert you.

**Tag editor (center bottom).** The contents of the text file, ready to edit. Input your tags
in the editor. You can use standard editing operations like copy, paste, select all, etc.
Click **Save** to write the file to disk. For an image that had no tags, Save creates a new text
file for you.

**Tag statistics (right).** A live count of every tag across all the text files in the open folder,
most-used first. This is the panel that keeps a dataset consistent — a glance tells you whether you
have been writing `long hair` in some files and `longhair` in others, and which of your concepts are
under-represented. The list refreshes when you open a folder and each time you save.

### Typical use

1. Click **Open Folder…**. Shoose your dataset folder.
2. Look down the list for rows marked `IMG`, which still need tags.
3. Click an entry. The image appears above, the empty editor below.
4. Type your comma-separated tags and click **Save**.
5. Check at the statistics panel to make sure you have used the right tags.
6. Click the next row and repeat.

## Things worth knowing

- **Save is manual.** Clicking another file in the list loads that file immediately and **any
  unsaved edits are lost without warning**.
- **Saving overwrites the whole text file** with what is in the editor. There is no undo, no version
  history, and no backup.
- **Tags are counted by exact text**, minus spaces around each comma. `blue eyes` and
  `blue  eyes` (two spaces) are counted as different tags.
- **Duplicate names confuse pairing.** If a folder contains both `01.png` and `01.jpg`, they are
  treated as one entry and only one of the two images will be shown.
- **Very large images** are loaded at full size and may take a moment to appear.
- **The app opens one folder at a time** and has no search, filter, rename, delete, or batch
  find-and-replace across files. Use your normal file manager for those jobs.

## Troubleshooting

### "Could not find the 'dotnet' command."
The .NET SDK is not installed, or the installer did not finish. Install it from
<https://dotnet.microsoft.com/download>, then restart your computer and try again.

### The launcher window flashes and disappears.
Run the app from a terminal instead (`dotnet run`, as described above) so the error message stays on
screen.

### The first launch fails with download or network errors.
The initial build needs internet access. Check your connection. Check if a VPN, firewall, or proxy is
blocking the connection.

### The file list is empty after opening a folder.
The folder contains no `.png`, `.jpg`, `.jpeg`, or `.txt` files directly inside it. Check you have
not selected a parent folder whose images are one level further down.

### An image will not display.
The file is damaged, or its contents do not match its extension (e.g., a `.png` that is really a `.webp`).
Open it in an image viewer to confirm. Re-save it in a supported format if needed.

### Some of my images are missing from the list.
Check if the images are in an unsupported format. Convert them to PNG or JPEG.

## Uninstalling

TagManager does not install itself into your system, so removing it is simple:

1. **Delete the TagManager folder.** That removes the app completely.
2. **Your datasets are untouched.** Any tag files you created stay in your dataset folders.

Optionally, if you want to reclaim disk space and are not using .NET for anything else:

- Delete the downloaded component cache at `~/.nuget/packages` (macOS/Linux) or
  `%UserProfile%\.nuget\packages` (Windows). **This cache is shared by every .NET program on your
  computer**, so only delete it if you are removing .NET entirely.
- Uninstall the .NET SDK: on Windows via **Settings → Apps → Installed apps**; on macOS by deleting
  `/usr/local/share/dotnet` and `~/.dotnet`.
