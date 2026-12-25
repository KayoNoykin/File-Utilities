namespace File_Utilities
{
    internal class FileManagement
    {
        // copy should handle directories, so needs to copy every file within the directory.
        // I'm just going to use the existing copy function for now, or this would be a nightmare for anything but text
        internal void Copy(string sourcePath, string outPath)
        {
            if (File.Exists(sourcePath))
            {
                CopyFile(sourcePath, outPath);
            }
            else if (Directory.Exists(sourcePath))
            {
                
            }
        }

        internal void CopyFile(string sourcePath, string outPath)
        {
            File.Copy(sourcePath, outPath);
        }

        internal void Move(string sourcePath, string outPath)
        {
            
        }
    }
}
