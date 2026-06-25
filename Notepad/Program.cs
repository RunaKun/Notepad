using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace main
{
    class Program
    {
        static void Main(string[] args)
        {
            //なんてひどいリスト
            List<string> POSITIVES = new() {"yes", "y", "Yes", "YES", "Y"};
            List<string> NEGATIVES = new() { "no", "n", "No", "NO", "N"};
            int left_position = 0;
            int top_position = 0;
            string PATH = "テスト.txt";
            int tmp_postion;
            if (!File.Exists(PATH))
            {
                Console.Write("ファイルが見つかりません、新しく生成しますか？(y/n): ");
                string input = Console.ReadLine();
                if (POSITIVES.Contains(input))
                {
                    
                }
                else if (NEGATIVES.Contains(input))
                {
                    Environment.Exit(0);
                }
                
            }
            List<string> fileData;
            fileData = File.ReadAllLines(PATH).ToList();
            while (true)
            {
                Console.Clear();
                for (int row = 0; row < fileData.Count(); row++)
                {
                    string line = fileData[row];
                    if (row == top_position)
                    {
                        Console.Write(line.Substring(0, left_position));

                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        char cursorChar = left_position < line.Length ? line[left_position] : ' ';
                        Console.Write(cursorChar);
                        Console.ResetColor();

                        if (left_position < line.Length)
                            Console.Write(line.Substring(left_position + 1));
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine(line);
                    }
                }
                Console.Write(top_position + "N" + left_position);
                Console.WriteLine("");
                for (int row = 0; row < fileData.Count(); row++)
                {
                    Console.Write(fileData[row]);
                }
                ConsoleKeyInfo input = Console.ReadKey(intercept: true);
                if (input.Modifiers == ConsoleModifiers.Control && input.Key == ConsoleKey.O)
                {
                    File.WriteAllLines(PATH, fileData);
                    left_position = 0;
                }
                if (input.Modifiers == ConsoleModifiers.Control && input.Key == ConsoleKey.Q)
                {
                    Environment.Exit(0);
                }
                switch (input.Key)
                {
                    case ConsoleKey.UpArrow:
                        top_position--;
                        if (top_position < 0) { top_position = 0; }
                        if (left_position > fileData[top_position].Length) { left_position = fileData[top_position].Length; }
                        break;
                    case ConsoleKey.DownArrow:
                        top_position++;
                        if (top_position > fileData.Count() - 1) { top_position = fileData.Count() - 1;}
                        if (left_position > fileData[top_position].Length ) { left_position = fileData[top_position].Length ; }
                        break;
                    case ConsoleKey.LeftArrow:
                        left_position--;
                        if (left_position < 0) 
                        {
                            if (top_position == 0) { left_position++; break; }
                            top_position--;
                            left_position = fileData[top_position].Length;
                        }
                        break;
                    case ConsoleKey.RightArrow:
                        left_position++;
                        if (top_position >= fileData.Count() - 1 && left_position >= fileData[top_position].Length) { left_position--; break; }
                        if (left_position > fileData[top_position].Length)
                        {
                            if (top_position > fileData.Count() - 1) { left_position = fileData[top_position].Length; break; }
                            left_position = 0;
                            top_position++;
                        }
                        break;
                    case ConsoleKey.Backspace:
                        if (left_position == 0 && top_position == 0) { break; }
                        if (left_position == 0)
                        {
                            tmp_postion = fileData[top_position-1].Length;
                            fileData[top_position - 1] += fileData[top_position];
                            fileData.RemoveAt(top_position);
                            top_position--;
                            left_position = tmp_postion;
                            break;
                        }
                        fileData[top_position] = fileData[top_position].Remove(left_position - 1, 1);
                        left_position--;
                        break;
                    case ConsoleKey.Enter:
                        fileData.Insert(top_position+1, fileData[top_position].Substring(left_position));
                        fileData[top_position] = fileData[top_position].Remove(left_position);
                        top_position++;
                        left_position = 0;
                        break;
                    default:
                        if (!char.IsControl(input.KeyChar))
                        {
                            fileData[top_position] = fileData[top_position].Insert(left_position, input.KeyChar.ToString());
                            left_position++;
                        }
                        break;
                }
            }
        }
    }
}