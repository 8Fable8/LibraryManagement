
using LibraryManagement.Models;
using LibraryManagement.Services;

DataStorage storage = new DataStorage();

LibraryService libraryService = new LibraryService(storage);
ReaderService readerService = new ReaderService(storage);

LoanService loanService = new LoanService(
    storage,
    libraryService,
    readerService
);

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n===== СИСТЕМА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ =====");
    Console.WriteLine("1. Управление книгами");
    Console.WriteLine("2. Управление читателями");
    Console.WriteLine("3. Выдача и возврат книг");
    Console.WriteLine("4. Поиск книг");
    Console.WriteLine("5. Просмотр доступных и выданных книг");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            ManageBooks();
            break;
        case "2":
            ManageReaders();
            break;
        case "3":
            ManageLoans();
            break;
        case "4":
            SearchBooks();
            break;
        case "5":
            ShowBookLists();
            break;
        case "0":
            isRunning = false;
            Console.WriteLine("Работа программы завершена.");
            break;
        default:
            Console.WriteLine("Неверный пункт меню.");
            break;
    }
}

void ManageBooks()
{
    bool back = false;

    while (!back)
    {
        Console.WriteLine("\n===== УПРАВЛЕНИЕ КНИГАМИ =====");
        Console.WriteLine("1. Добавить книгу");
        Console.WriteLine("2. Показать все книги");
        Console.WriteLine("3. Изменить книгу");
        Console.WriteLine("4. Удалить книгу");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                AddBook();
                break;
            case "2":
                ShowAllBooks();
                break;
            case "3":
                UpdateBook();
                break;
            case "4":
                DeleteBook();
                break;
            case "0":
                back = true;
                break;
            default:
                Console.WriteLine("Неверный пункт меню.");
                break;
        }
    }
}

void AddBook()
{
    Console.WriteLine("\n===== ДОБАВЛЕНИЕ КНИГИ =====");

    Book book = new Book();

    Console.Write("Название: ");
    book.Title = Console.ReadLine() ?? "";

    Console.Write("Автор: ");
    book.Author = Console.ReadLine() ?? "";

    book.Year = ReadInt("Год издания: ");

    Console.Write("Жанр: ");
    book.Genre = Console.ReadLine() ?? "";

    Console.Write("ISBN: ");
    book.ISBN = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(book.Title) ||
        string.IsNullOrWhiteSpace(book.Author) ||
        string.IsNullOrWhiteSpace(book.Genre) ||
        string.IsNullOrWhiteSpace(book.ISBN))
    {
        Console.WriteLine("Все поля должны быть заполнены.");
        return;
    }

    if (libraryService.AddBook(book))
    {
        Console.WriteLine("Книга успешно добавлена.");
    }
    else
    {
        Console.WriteLine("Книга с таким ISBN уже существует.");
    }
}

void ShowAllBooks()
{
    List<Book> books = libraryService.GetAllBooks();

    if (books.Count == 0)
    {
        Console.WriteLine("В библиотеке пока нет книг.");
        return;
    }

    Console.WriteLine("\n===== СПИСОК КНИГ =====");

    foreach (Book book in books)
    {
        Console.WriteLine(
            $"ID: {book.Id} | {book.Title} | {book.Author} | " +
            $"{book.Year} | {book.Genre} | ISBN: {book.ISBN}"
        );
    }
}

void UpdateBook()
{
    ShowAllBooks();

    int id = ReadInt("\nВведите ID книги для изменения: ");

    Book? existingBook = libraryService.GetAllBooks()
        .FirstOrDefault(b => b.Id == id);

    if (existingBook == null)
    {
        Console.WriteLine("Книга не найдена.");
        return;
    }

    Book updatedBook = new Book();

    Console.Write("Новое название: ");
    updatedBook.Title = Console.ReadLine() ?? "";

    Console.Write("Новый автор: ");
    updatedBook.Author = Console.ReadLine() ?? "";

    updatedBook.Year = ReadInt("Новый год издания: ");

    Console.Write("Новый жанр: ");
    updatedBook.Genre = Console.ReadLine() ?? "";

    Console.Write("Новый ISBN: ");
    updatedBook.ISBN = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(updatedBook.Title) ||
        string.IsNullOrWhiteSpace(updatedBook.Author) ||
        string.IsNullOrWhiteSpace(updatedBook.Genre) ||
        string.IsNullOrWhiteSpace(updatedBook.ISBN))
    {
        Console.WriteLine("Все поля должны быть заполнены.");
        return;
    }

    if (libraryService.UpdateBook(id, updatedBook))
    {
        Console.WriteLine("Информация о книге обновлена.");
    }
    else
    {
        Console.WriteLine("Не удалось изменить книгу. Проверьте ISBN.");
    }
}

void DeleteBook()
{
    ShowAllBooks();

    int id = ReadInt("\nВведите ID книги для удаления: ");

    bool result = libraryService.DeleteBook(id);

    if (result)
    {
        Console.WriteLine("Книга удалена.");
    }
    else
    {
        Console.WriteLine("Книга не найдена.");
    }
}

void ManageReaders()
{
    bool back = false;

    while (!back)
    {
        Console.WriteLine("\n===== УПРАВЛЕНИЕ ЧИТАТЕЛЯМИ =====");
        Console.WriteLine("1. Зарегистрировать читателя");
        Console.WriteLine("2. Показать всех читателей");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите действие: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                AddReader();
                break;
            case "2":
                ShowReaders();
                break;
            case "0":
                back = true;
                break;
            default:
                Console.WriteLine("Неверный пункт меню.");
                break;
        }
    }
}

void AddReader()
{
    Console.WriteLine("\n===== РЕГИСТРАЦИЯ ЧИТАТЕЛЯ =====");

    Console.Write("ФИО читателя: ");
    string fullName = Console.ReadLine() ?? "";

    Console.Write("Номер телефона: ");
    string phone = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(fullName))
    {
        Console.WriteLine("Необходимо указать ФИО.");
        return;
    }

    Reader reader = new Reader
    {
        FullName = fullName,
        Phone = phone
    };

    readerService.AddReader(reader);

    Console.WriteLine("Читатель успешно зарегистрирован.");
}

void ShowReaders()
{
    List<Reader> readers = readerService.GetAllReaders();

    if (readers.Count == 0)
    {
        Console.WriteLine("Список читателей пуст.");
        return;
    }

    Console.WriteLine("\n===== СПИСОК ЧИТАТЕЛЕЙ =====");

    foreach (Reader reader in readers)
    {
        Console.WriteLine(
            $"ID: {reader.Id} | {reader.FullName} | Телефон: {reader.Phone}"
        );
    }
}

void ManageLoans()
{
    Console.WriteLine("\n===== ВЫДАЧА И ВОЗВРАТ КНИГ =====");
    Console.WriteLine("1. Выдать книгу");
    Console.WriteLine("2. Вернуть книгу");
    Console.Write("Выберите действие: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        ShowAvailableBooks();
        ShowReaders();

        int bookId = ReadInt("\nВведите ID книги: ");
        int readerId = ReadInt("Введите ID читателя: ");

        if (loanService.IssueBook(bookId, readerId))
        {
            Console.WriteLine("Книга успешно выдана.");
        }
        else
        {
            Console.WriteLine("Не удалось выдать книгу. Проверьте ID и доступность книги.");
        }
    }
    else if (choice == "2")
    {
        ShowIssuedBooks();

        int bookId = ReadInt("\nВведите ID возвращаемой книги: ");

        if (loanService.ReturnBook(bookId))
        {
            Console.WriteLine("Книга успешно возвращена.");
        }
        else
        {
            Console.WriteLine("Эта книга не числится выданной.");
        }
    }
    else
    {
        Console.WriteLine("Неверный пункт меню.");
    }
}

void SearchBooks()
{
    Console.WriteLine("\n===== ПОИСК КНИГ =====");
    Console.WriteLine("1. По названию");
    Console.WriteLine("2. По автору");
    Console.WriteLine("3. По жанру");
    Console.Write("Выберите способ поиска: ");

    string choice = Console.ReadLine() ?? "";

    Console.Write("Введите поисковый запрос: ");
    string query = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(query))
    {
        Console.WriteLine("Поисковый запрос не может быть пустым.");
        return;
    }

    IEnumerable<Book> results = libraryService.GetAllBooks();

    switch (choice)
    {
        case "1":
            results = results.Where(b =>
                b.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
            break;
        case "2":
            results = results.Where(b =>
                b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
            break;
        case "3":
            results = results.Where(b =>
                b.Genre.Contains(query, StringComparison.OrdinalIgnoreCase));
            break;
        default:
            Console.WriteLine("Неверный способ поиска.");
            return;
    }

    List<Book> foundBooks = results.ToList();

    if (foundBooks.Count == 0)
    {
        Console.WriteLine("Книги не найдены.");
        return;
    }

    Console.WriteLine("\nРезультаты поиска:");

    foreach (Book book in foundBooks)
    {
        Console.WriteLine(
            $"ID: {book.Id} | {book.Title} | {book.Author} | {book.Genre}"
        );
    }
}

void ShowBookLists()
{
    ShowAvailableBooks();
    ShowIssuedBooks();
}

void ShowAvailableBooks()
{
    Console.WriteLine("\n===== ДОСТУПНЫЕ КНИГИ =====");

    List<Book> availableBooks = libraryService.GetAllBooks()
        .Where(b => !loanService.GetActiveLoans()
            .Any(l => l.BookId == b.Id))
        .ToList();

    if (availableBooks.Count == 0)
    {
        Console.WriteLine("Нет доступных книг.");
        return;
    }

    foreach (Book book in availableBooks)
    {
        Console.WriteLine(
            $"ID: {book.Id} | {book.Title} | {book.Author}"
        );
    }
}

void ShowIssuedBooks()
{
    Console.WriteLine("\n===== ВЫДАННЫЕ КНИГИ =====");

    List<Loan> activeLoans = loanService.GetActiveLoans();

    if (activeLoans.Count == 0)
    {
        Console.WriteLine("Сейчас нет выданных книг.");
        return;
    }

    foreach (Loan loan in activeLoans)
    {
        Book? book = libraryService.GetAllBooks()
            .FirstOrDefault(b => b.Id == loan.BookId);

        Reader? reader = readerService.GetReaderById(loan.ReaderId);

        if (book != null)
        {
            string readerName = reader?.FullName ?? "Неизвестный читатель";

            Console.WriteLine(
                $"ID: {book.Id} | {book.Title} | Читатель: {readerName} | " +
                $"Дата выдачи: {loan.IssueDate:dd.MM.yyyy}"
            );
        }
    }
}

int ReadInt(string message)
{
    while (true)
    {
        Console.Write(message);

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            return number;
        }

        Console.WriteLine("Введите целое число.");
    }
}
