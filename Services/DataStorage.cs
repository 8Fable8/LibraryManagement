using System.Text.Json;
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class DataStorage
    {
        private readonly string dataFolder = "Data";

        private readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public DataStorage()
        {
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }
        }

        public List<Book> LoadBooks()
        {
            return LoadData<Book>("books.json");
        }

        public List<Reader> LoadReaders()
        {
            return LoadData<Reader>("readers.json");
        }

        public List<Loan> LoadLoans()
        {
            return LoadData<Loan>("loans.json");
        }

        public void SaveBooks(List<Book> books)
        {
            SaveData("books.json", books);
        }

        public void SaveReaders(List<Reader> readers)
        {
            SaveData("readers.json", readers);
        }

        public void SaveLoans(List<Loan> loans)
        {
            SaveData("loans.json", loans);
        }

        private List<T> LoadData<T>(string fileName)
        {
            string filePath = Path.Combine(dataFolder, fileName);

            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        private void SaveData<T>(string fileName, List<T> data)
        {
            string filePath = Path.Combine(dataFolder, fileName);
            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(filePath, json);
        }
    }
}