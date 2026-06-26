using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace main
{
    class Program
    {
        static List<string> set_blank(List<string> fileData)
        {
            /*
             * 空白を入れている理由について
             * 削除などの操作は選択している文字の一文字後ろを削除する形なので最後尾に空白がないと最後尾の文字を消したり
             * 最後尾の文字から文字を伸ばしたりできなくなってしまうのでつけました
             * ファイル保存時に最後尾の空白は削除されます。
             * またDownArrowの113行目の最後らへんの-1処理もこの空白があるため-1をしないと空白の後ろに行ってしまうのでつけました
            */
            if (fileData.Count == 0)
            {
                fileData.Add(" "); // リスト内に何もない場合。
            }
            else
            {
                fileData[fileData.Count - 1] += " "; // 最後の文字を変更できるようにリスト上のみ最後の文字のあとに空白を挿入。
            }
            return fileData;
        }
        static void Main(string[] args)
        {
            int left_position = 0;
            int top_position = 0;
            int tmp_postion;
            string path;
            List<string> fileData;
            if (args.Length == 0)
            {
                Console.Write("pathを入力してください: ");
                path = Console.ReadLine();
            }
            else
            {
                path = args[0];
            }
            if (!File.Exists(path))
            {
                Console.Write("ファイルが見つかりません、新しく生成しますか？(y/n): ");
                string input = Console.ReadLine();
                if (input.ToLower() == "y")
                {
                    File.WriteAllText(path,"");
                }
                else if (input.ToLower() == "n")
                {
                    Environment.Exit(0);
                }
                else 
                {
                    Console.WriteLine("無効な入力");
                    Environment.Exit(1);
                }
            }
            fileData = File.ReadAllLines(path).ToList();
            fileData = set_blank(fileData);
            while (true)
            {
                Console.Clear();
                for (int row = 0; row < fileData.Count; row++)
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
                ConsoleKeyInfo input = Console.ReadKey(intercept: true);
                if (input.Modifiers == ConsoleModifiers.Control && input.Key == ConsoleKey.O) // 保存
                {   
                    //最後の空白削除
                    fileData[fileData.Count - 1] = fileData[fileData.Count-1].Remove(fileData[fileData.Count-1].Length-1);
                    File.WriteAllText(path, string.Join(Environment.NewLine, fileData));
                    fileData = set_blank(fileData);
                    left_position = 0;
                    continue;
                }
                if (input.Modifiers == ConsoleModifiers.Control && input.Key == ConsoleKey.Q) // 終了
                {
                    Environment.Exit(0);
                }
                switch (input.Key)
                {
                    case ConsoleKey.UpArrow:
                        top_position--;
                        if (top_position < 0) { left_position = 0; top_position = 0; }
                        if (left_position > fileData[top_position].Length) { left_position = fileData[top_position].Length; }
                        break;
                    case ConsoleKey.DownArrow:
                        top_position++;
                        if (top_position > fileData.Count - 1) { top_position = fileData.Count - 1; left_position = fileData[fileData.Count - 1].Length-1; }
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
                        if (top_position >= fileData.Count - 1 && left_position >= fileData[top_position].Length) { left_position--; break; }
                        if (left_position > fileData[top_position].Length)
                        {
                            if (top_position > fileData.Count - 1) { left_position = fileData[top_position].Length; break; }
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