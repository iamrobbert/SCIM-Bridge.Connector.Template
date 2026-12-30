// Names this connector after your target system: dotnet run rename.cs Acme
// Renames files, folders and their contents, and removes what is only about the template, this script included.

using System.Text;
using System.Text.RegularExpressions;

const string Placeholder = "MyTarget";

if (args.Length != 1 || !Regex.IsMatch(args[0], "^[A-Za-z][A-Za-z0-9]*$"))
{
    Console.Error.WriteLine("Usage: dotnet run rename.cs <Name>");
    Console.Error.WriteLine("The name becomes part of class names and settings: letters and digits only, starting with a letter, such as Acme.");
    return 1;
}

var name = args[0];
var root = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
if (!File.Exists(Path.Combine(root, $"{Placeholder}.slnx")))
{
    Console.Error.WriteLine($"{Placeholder}.slnx not found in {root}: this connector already has its own name.");
    return 1;
}

File.Delete(Path.Combine(root, "rename.cs"));
File.Delete(Path.Combine(root, ".github", "workflows", "rename.yml"));

// The template's license names the template's author. Keep the file if it was already replaced.
var license = Path.Combine(root, "LICENSE");
var removedLicense = File.Exists(license) && File.ReadAllText(license).Contains("Copyright (c) 2026 Robbert");
if (removedLicense)
{
    File.Delete(license);
}

Rename(new DirectoryInfo(root));

Console.WriteLine($"Renamed {Placeholder} to {name}. Check the result with: dotnet build");
if (removedLicense)
{
    Console.WriteLine("Removed the template's LICENSE. Add your own before you publish the connector.");
}
return 0;

void Rename(DirectoryInfo directory)
{
    foreach (var file in directory.GetFiles())
    {
        // Latin1 maps every byte to one character and back, so encodings, line endings and binary files survive.
        var text = File.ReadAllText(file.FullName, Encoding.Latin1);
        var renamed = Replace(file.Name == "README.md" ? RemoveTemplateNotes(text) : text);
        if (renamed != text)
        {
            File.WriteAllText(file.FullName, renamed, Encoding.Latin1);
        }
        if (Replace(file.Name) != file.Name)
        {
            file.MoveTo(Path.Combine(directory.FullName, Replace(file.Name)));
        }
    }

    foreach (var child in directory.GetDirectories())
    {
        if (child.Name is ".git" or ".vs" or "bin" or "obj")
        {
            continue;
        }
        Rename(child);
        if (Replace(child.Name) != child.Name)
        {
            child.MoveTo(Path.Combine(directory.FullName, Replace(child.Name)));
        }
    }
}

string Replace(string text) => text
    .Replace(Placeholder, name)
    .Replace(Placeholder.ToLowerInvariant(), name.ToLowerInvariant());

// The README parts that are only about the template itself.
static string RemoveTemplateNotes(string text) =>
    Regex.Replace(text, @"\r?\n<!-- template -->.*?<!-- /template -->\r?\n", "", RegexOptions.Singleline);
