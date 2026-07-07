// See https://aka.ms/new-console-template for more information

/




// 1. Read raw input from correct folder, to do so, asking for Project info
var prjName = Console.ReadLine()!;

if (string.IsNullOrEmpty(prjName))
{
    // K
}

await new SrsAgent.SrsAgent().Run();