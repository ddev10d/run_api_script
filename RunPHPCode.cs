using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace run_api_scripts
{
    internal class RunPHPCode
    {
        public void Run()
        {
            string phpFilePath = "D://input.php";
            // Create a new Process object.
            Process process = new Process();
            // Set the StartInfo.FileName property to the path of the CMD executable.
            process.StartInfo.FileName = "php";
            // Set the StartInfo.Arguments property to the CMD command that you want to execute.
            process.StartInfo.Arguments = $"\"{phpFilePath}\"";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            // Start the process.
            process.Start();
            // Wait for the process to finish.
            process.WaitForExit();
            // Read the output of the process.
            string output = process.StandardOutput.ReadToEnd();
            // Display the output of the process.
            Console.WriteLine(output);
        }
    }
}
