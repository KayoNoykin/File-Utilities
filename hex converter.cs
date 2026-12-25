using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace File_Utilities
{
    internal class HexConverter
    {
        // currently writing for files where the decimal number occurs first
        internal void ConvertFile(string sourcePath, string outPath, int offset = 0)
        {
            StreamReader sr = new StreamReader(sourcePath);
            StreamWriter sw = new StreamWriter(outPath);
            string? line = sr.ReadLine();
            while (line != null)
            {
                string[] parts = line.Split(' ', 2);
                int decNum = int.Parse(parts[0]);
                string text = parts[1];

                string hexNum = DecToHex(decNum, offset);

                string output = $"{decNum.ToString()} {text} {hexNum}";
                sw.WriteLine(output);
                line = sr.ReadLine();
            }
            sr.Close();
            sw.Close();
            // change to using streamreader?
            // foreach (var line in File.ReadLines(sourcePath))
            // {
            //     string[] parts = line.Split(' ', 2);
            //     int decNum = int.Parse(parts[0]);
            //     string text = parts[1];
            //
            //     string hexNum = DecToHex(decNum, offset);
            //
            //     string output = $"{decNum} {text} {hexNum}";
            //     File.AppendAllLines(outPath, output);
            // }
        }

        // could just use int.ToString('x), but will write own converter
        private string DecToHex(int decNum, int offset = 0)
        {
            int quotient = decNum;
            if (offset != 0) quotient += offset;
            int i = 1;
            Dictionary<int, string> hexDigits = new();
            string result = "";
            
            // divide by 16, remainder is hex value, divide again
            do
            {
                int remainder = quotient % 16;
                string hexValue = HexDigits(remainder);
                hexDigits[i] = hexValue;
                i++;
                quotient /= 16;
            } while ((quotient / 16) > 0);

            for (int j = i; j > 0; j--)
            {
                result += hexDigits[j];
            }

            result = result.PadLeft(8, '0');
            result = "0x" + result;

            return result;
        }

        private string HexDigits(int digit)
        {
            switch (digit)
            {
                case < 0:
                case > 15:    
                    Console.WriteLine($"invalid value {digit}");
                    return "ERROR";
                
                case 10:
                    return "A";
                
                case 11:
                    return "B";
                
                case 12:
                    return "C";
                
                case 13:
                    return "D";
                
                case 14:
                    return "E";
                case 15:
                    return "F";
                default:
                    return digit.ToString();
            }
        }
    }
}
