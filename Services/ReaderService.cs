
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class ReaderService
    {
        private List<Reader> readers;
        private DataStorage storage;

        public ReaderService(DataStorage storage)
        {
            this.storage = storage;
            readers = storage.LoadReaders();
        }

        public List<Reader> GetAllReaders()
        {
            return readers;
        }

        public Reader? GetReaderById(int id)
        {
            return readers.FirstOrDefault(r => r.Id == id);
        }

        public void AddReader(Reader reader)
        {
            reader.Id = readers.Count > 0
                ? readers.Max(r => r.Id) + 1
                : 1;

            readers.Add(reader);
            storage.SaveReaders(readers);
        }
    }
}
