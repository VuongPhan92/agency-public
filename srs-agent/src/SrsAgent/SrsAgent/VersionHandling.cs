using System;
using System.Collections.Generic;
using System.Text;

namespace SrsAgent
{
    public class VersionHandling
    {

        public void Versioning(string projectName,string rawFileName)
        {
            var latestVersion = "v1.0";
            Console.WriteLine($"Project:{projectName}");
            Console.WriteLine($"Latest version: {latestVersion}");
            Console.WriteLine($"This input will be processed as: {latestVersion}");
            Console.WriteLine($"{projectName}/raw/{latestVersion}/{rawFileName}";
            Console.WriteLine($"Confirm:");
            Console.WriteLine($"1- Yes");
            Console.WriteLine($"2- No");
            var userSelection = Console.ReadLine();


        }
    }
}
