using System.Diagnostics;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            //Process process = new Process();
            //process.StartInfo.FileName = "cmd.exe";
            //process.StartInfo.Arguments = "/C dir";
            //process.StartInfo.RedirectStandardOutput = true;
            //process.StartInfo.UseShellExecute = false;
            //process.StartInfo.CreateNoWindow = true;

            //process.Start();
            //string output = process.StandardOutput.ReadToEnd();
            //process.WaitForExit();

            //Console.WriteLine(output);
            //#2
            //Process process = new Process();
            //process.StartInfo.FileName = "ping";
            //process.StartInfo.Arguments = "127.0.0.1 -n 2";
            //process.StartInfo.RedirectStandardOutput = true;
            //process.StartInfo.UseShellExecute = false;
            //process.StartInfo.CreateNoWindow = true;

            //process.Start();
            //string result = process.StandardOutput.ReadToEnd();
            //process.WaitForExit();

            //Console.WriteLine(result);
            //#3
            //Process[] processes = Process.GetProcesses();

            //foreach (Process p in processes)
            //{
            //    if (p.Id >= 1000)
            //        Console.WriteLine($"ID: {p.Id}, Назва: {p.ProcessName}");
            //}
            //#4
            //Process[] notepads = Process.GetProcessesByName("notepad");
            //foreach (Process p in notepads)
            //{
            //    Console.WriteLine($"Closed: {p.ProcessName} (ID: {p.Id})");
            //    p.Kill();
            //}

            //Console.WriteLine("All process closed.");
        }
    }
}
