using System.Runtime.CompilerServices;

namespace DotNetPractice;

// The folder of this project, so that data files do not depend on which application uses the library.
public static class Paths
{
    public static string Root => Path.GetDirectoryName(ThisFile())!;

    static string ThisFile([CallerFilePath] string path = "") => path;
}
