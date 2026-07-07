namespace Scanner
{
    public static class HintLoader
    {
        public static string LoadHints(string filePath)
        {
            var hints = File.ReadAllLines(filePath)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line))   // remove empty
                .Where(line => !line.StartsWith("#"))         // remove comments
                .ToList();

            return string.Join(", ", hints);
        }
    }
}
