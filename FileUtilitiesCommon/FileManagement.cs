using System.Diagnostics;

namespace FileUtilitiesCommon
{
    public class FileManagement
    {
        // copy should handle directories, so needs to copy every file within the directory.
        // I'm just going to use the existing copy function for now, or this would be a nightmare for anything but text
        // Should I add a dryrun flag to not modify files when enabled?
        public static void Copy(string sourcePath, string outPath, bool dryrun = false)
        {
            if (File.Exists(sourcePath))
            {
                CopyFile(sourcePath, outPath, dryrun);
#if DEBUG
                Debug.WriteLine($"Copying {sourcePath} to {outPath}");
#endif
            }
            else if (Directory.Exists(sourcePath))
            {
                string[] files = Directory.GetFiles(sourcePath);
                string[] directories = Directory.GetDirectories(sourcePath);
                string[] contents = files.Union(directories).ToArray();
                foreach (string dest in contents)
                {
                    // get relative path from absolute path
                    string relPath = dest.Remove(0, sourcePath.Length);
                    // create new outpath relative to outpath directory
                    string relOut = outPath + relPath;
#if DEBUG
                    Debug.WriteLine($"relPath for {dest} in {sourcePath} = {relPath}");
                    Debug.WriteLine($"relOut for {dest} to {outPath} = {relOut}");
#endif
                    //Recursive copy to handle file trees
                    Copy(dest, relOut, dryrun);
                }
            }
        }

        internal static void CopyFile(string sourcePath, string outPath, bool dryrun = false)
        {
            if (!dryrun) File.Copy(sourcePath, outPath);
        }

        public static void MoveFiles(string sourcePath, string outPath, bool dryrun = false)
        {
            Copy(sourcePath, outPath, dryrun);
            // Delete original files
        }
    }
}
