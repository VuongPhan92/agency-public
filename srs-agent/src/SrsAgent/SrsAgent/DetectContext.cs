using DomainContracts.Models;

namespace SrsAgent
{
    public class DetectContext
    {
        private readonly string _baseDirectory;

        public DetectContext(string baseDirectory)
        {
            _baseDirectory = baseDirectory; 
        }

        public ProjectContext DetectIntent( bool isSkipDetectRaw=false)
        {
            // 0.Read Input folder
            if (!isSkipDetectRaw)
            {
                var raw = File.ReadAllText(@"D:\agency\srs-agent\input\raw_requirements.md");
                var fileName = Path.GetFileName(raw);
                Console.WriteLine($"Detected raw requirement: {fileName}");
            }
   
            Console.WriteLine($"No project context found, please select the project context:");
            Console.WriteLine($"1- New project ");
            Console.WriteLine($"2- Existing project ");
            Console.WriteLine($"------------------------------------------------------------");
            Console.WriteLine($"Input your selection:");
            var userSelection = Console.ReadLine();

            // 1. Check context
            var isNew = false;

            if (userSelection != null)
            {
                if (userSelection.ToString().Equals("1".))
                {
                    isNew = true;
                }
                if (userSelection.ToString().Equals("2"))
                {
                    isNew = false;
                }
            }

            var contextDirectory = Path.Combine(_baseDirectory, "ProjectContext");

            var projectId = string.Empty;
            var projectName =string.Empty;
            var version = string.Empty;
            var basePath= string.Empty;
            // 2. Load current avaialble project context for user to select
            if (!isNew)
            {
                var projectDirectories = new DirectoryInfo(contextDirectory).EnumerateDirectories("*", searchOption: SearchOption.TopDirectoryOnly);

                Console.WriteLine($"Available projects:");
                foreach (var directory in projectDirectories)
                {
                    Console.WriteLine($"{directory.FullName}");
                }
            }
            else
            {
                Console.WriteLine($"New project name:");
                var newProjectName = Console.ReadLine()!;
                basePath = Path.Combine(contextDirectory, newProjectName);
                Directory.CreateDirectory(basePath);

                Console.WriteLine($"New projects created success");
            }

            return new ProjectContext(projectId, projectName, version, basePath);
        }
    }
}
