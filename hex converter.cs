using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace File_Utilities
{
    internal class hex_converter
    {
        // currently writing for files where the decimal number occurs first
        internal void ConvertFile(string sourcePath, string outPath, uint offset = 0)
        {
            string sourceFile = sourcePath;
            // change to using streamreader?
            foreach (var line in File.ReadLines(sourceFile))
            {
                string[] parts = line.Split(' ', 2);
                int decNum = int.Parse(parts[0]);
                string text = parts[1];

                uint hexNum = DecToHex(decNum);
                if (offset != 0)
                {
                    hexNum += offset;
                }

                string output = $"{decNum} {text} {hexNum}";
                File.AppendAllLines(outPath, output);
            }
        }

        private uint DecToHex(int decNum)
        {
            
        }
    }
}
