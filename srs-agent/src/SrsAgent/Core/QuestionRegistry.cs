using System.Text.Json;

namespace Core
{
    // Đọc/ghi open questions/ contradictions data
    public class QuestionRegistry<T>
    {
        private string _filePath;

        public QuestionRegistry(string filePath) => _filePath = filePath;

        public List<T> Load()
        {
            if (!File.Exists(_filePath)) return new();

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_filePath))!;
        }

        public void Save(List<T> questions)
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(questions, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
