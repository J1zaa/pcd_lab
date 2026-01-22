using lab3.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        /// <summary>
        /// Test pentru clasa Book
        /// </summary>
        [HttpGet("book")]
        public IActionResult TestBook()
        {
            var results = new List<string>();
            bool allPassed = true;

            try
            {
                // Test 1: Crearea cartii
                results.Add("=== TEST 1: Crearea cartii ===");
                var book = new Book(1, "Test Carte", "Test Autor");
                bool test1 = book.Id == 1 && book.Title == "Test Carte" && book.Author == "Test Autor";
                results.Add($"Crearea cartii: {(test1 ? "PASSED" : "FAILED")}");
                allPassed &= test1;

                // Test 2: Valori initiale
                results.Add("=== TEST 2: Valori initiale ===");
                bool test2 = book.IsAvailable == true && book.TimesRead == 0;
                results.Add($"IsAvailable=true, TimesRead=0: {(test2 ? "PASSED" : "FAILED")}");
                allPassed &= test2;

                // Test 3: Incrementare TimesRead
                results.Add("=== TEST 3: Incrementare TimesRead ===");
                book.TimesRead++;
                bool test3 = book.TimesRead == 1;
                results.Add($"TimesRead incrementat la 1: {(test3 ? "PASSED" : "FAILED")}");
                allPassed &= test3;

                // Test 4: ToString
                results.Add("=== TEST 4: ToString ===");
                string str = book.ToString();
                bool test4 = str.Contains("Test Carte") && str.Contains("Test Autor");
                results.Add($"ToString contine date: {(test4 ? "PASSED" : "FAILED")}");
                allPassed &= test4;

                results.Add("");
                results.Add($"=== REZULTAT FINAL: {(allPassed ? "TOATE TESTELE AU TRECUT" : "UNELE TESTE AU ESUAT")} ===");
            }
            catch (Exception ex)
            {
                results.Add($"EROARE: {ex.Message}");
                allPassed = false;
            }

            return Ok(new { passed = allPassed, results = results });
        }

        /// <summary>
        /// Test pentru clasa Library
        /// </summary>
        [HttpGet("library")]
        public IActionResult TestLibrary()
        {
            var results = new List<string>();
            bool allPassed = true;

            try
            {
                // Test 1: Crearea bibliotecii
                results.Add("=== TEST 1: Crearea bibliotecii ===");
                var library = new Library();
                bool test1 = library.GetBookCount() == 0;
                results.Add($"Biblioteca goala initial: {(test1 ? "PASSED" : "FAILED")}");
                allPassed &= test1;

                // Test 2: Adaugarea cartii
                results.Add("=== TEST 2: Adaugarea cartii ===");
                library.AddBook("Carte Test", "Autor Test");
                bool test2 = library.GetBookCount() == 1;
                results.Add($"O carte adaugata: {(test2 ? "PASSED" : "FAILED")}");
                allPassed &= test2;

                // Test 3: Citirea cartii
                results.Add("=== TEST 3: Citirea cartii ===");
                var book = library.ReadBook(1, "Cititor Test");
                bool test3 = book != null && book.TimesRead >= 1;
                results.Add($"Cartea citita cu succes: {(test3 ? "PASSED" : "FAILED")}");
                allPassed &= test3;

                // Test 4: GetAllBooks
                results.Add("=== TEST 4: GetAllBooks ===");
                var books = library.GetAllBooks();
                bool test4 = books.Count == 1;
                results.Add($"GetAllBooks returneaza lista corecta: {(test4 ? "PASSED" : "FAILED")}");
                allPassed &= test4;

                // Test 5: Log
                results.Add("=== TEST 5: Log ===");
                var log = library.GetLog();
                bool test5 = log.Count > 0;
                results.Add($"Log-ul contine intrari: {(test5 ? "PASSED" : "FAILED")}");
                allPassed &= test5;

                // Test 6: Reset
                results.Add("=== TEST 6: Reset ===");
                library.Reset();
                bool test6 = library.GetBookCount() == 0;
                results.Add($"Reset functioneaza: {(test6 ? "PASSED" : "FAILED")}");
                allPassed &= test6;

                // Test 7: Sincronizare (acces concurent)
                results.Add("=== TEST 7: Sincronizare ===");
                var lib = new Library();
                var tasks = new List<Task>();
                for (int i = 0; i < 10; i++)
                {
                    int idx = i;
                    tasks.Add(Task.Run(() => lib.AddBook($"Carte {idx}", $"Autor {idx}")));
                }
                Task.WaitAll(tasks.ToArray());
                bool test7 = lib.GetBookCount() == 10;
                results.Add($"10 carti adaugate concurent: {(test7 ? "PASSED" : "FAILED")}");
                allPassed &= test7;

                results.Add("");
                results.Add($"=== REZULTAT FINAL: {(allPassed ? "TOATE TESTELE AU TRECUT" : "UNELE TESTE AU ESUAT")} ===");
            }
            catch (Exception ex)
            {
                results.Add($"EROARE: {ex.Message}");
                allPassed = false;
            }

            return Ok(new { passed = allPassed, results = results });
        }

        /// <summary>
        /// Test pentru clasa Writer
        /// </summary>
        [HttpGet("writer")]
        public IActionResult TestWriter()
        {
            var results = new List<string>();
            bool allPassed = true;

            try
            {
                // Test 1: Crearea scriitorului
                results.Add("=== TEST 1: Crearea scriitorului ===");
                var library = new Library();
                var writer = new Writer(1, "Scriitor Test", library, 5);
                bool test1 = writer.Id == 1 && writer.Name == "Scriitor Test" && writer.BooksToWrite == 5;
                results.Add($"Scriitor creat corect: {(test1 ? "PASSED" : "FAILED")}");
                allPassed &= test1;

                // Test 2: Stare initiala
                results.Add("=== TEST 2: Stare initiala ===");
                bool test2 = writer.BooksWritten == 0 && writer.IsWorking == false;
                results.Add($"BooksWritten=0, IsWorking=false: {(test2 ? "PASSED" : "FAILED")}");
                allPassed &= test2;

                // Test 3: Scrierea cartilor
                results.Add("=== TEST 3: Scrierea cartilor ===");
                writer.Start();
                writer.WaitForCompletion();
                bool test3 = writer.BooksWritten == 5;
                results.Add($"5 carti scrise: {(test3 ? "PASSED" : "FAILED")}");
                allPassed &= test3;

                // Test 4: Cartile sunt in biblioteca
                results.Add("=== TEST 4: Cartile sunt in biblioteca ===");
                bool test4 = library.GetBookCount() == 5;
                results.Add($"Biblioteca are 5 carti: {(test4 ? "PASSED" : "FAILED")}");
                allPassed &= test4;

                // Test 5: IsWorking devine false dupa finalizare
                results.Add("=== TEST 5: IsWorking dupa finalizare ===");
                bool test5 = writer.IsWorking == false;
                results.Add($"IsWorking=false dupa finalizare: {(test5 ? "PASSED" : "FAILED")}");
                allPassed &= test5;

                results.Add("");
                results.Add($"=== REZULTAT FINAL: {(allPassed ? "TOATE TESTELE AU TRECUT" : "UNELE TESTE AU ESUAT")} ===");
            }
            catch (Exception ex)
            {
                results.Add($"EROARE: {ex.Message}");
                allPassed = false;
            }

            return Ok(new { passed = allPassed, results = results });
        }

        /// <summary>
        /// Test pentru clasa Reader
        /// </summary>
        [HttpGet("reader")]
        public IActionResult TestReader()
        {
            var results = new List<string>();
            bool allPassed = true;

            try
            {
                // Test 1: Crearea cititorului
                results.Add("=== TEST 1: Crearea cititorului ===");
                var library = new Library();
                var reader = new Reader(1, "Cititor Test", library, 3);
                bool test1 = reader.Id == 1 && reader.Name == "Cititor Test" && reader.BooksToRead == 3;
                results.Add($"Cititor creat corect: {(test1 ? "PASSED" : "FAILED")}");
                allPassed &= test1;

                // Test 2: Stare initiala
                results.Add("=== TEST 2: Stare initiala ===");
                bool test2 = reader.BooksRead == 0 && reader.IsWorking == false;
                results.Add($"BooksRead=0, IsWorking=false: {(test2 ? "PASSED" : "FAILED")}");
                allPassed &= test2;

                // Test 3: Pregatim biblioteca cu carti
                results.Add("=== TEST 3: Pregatire biblioteca ===");
                library.AddBook("Carte 1", "Autor 1");
                library.AddBook("Carte 2", "Autor 2");
                library.AddBook("Carte 3", "Autor 3");
                bool test3 = library.GetBookCount() == 3;
                results.Add($"3 carti adaugate in biblioteca: {(test3 ? "PASSED" : "FAILED")}");
                allPassed &= test3;

                // Test 4: Citirea cartilor
                results.Add("=== TEST 4: Citirea cartilor ===");
                reader.Start();
                reader.WaitForCompletion();
                bool test4 = reader.BooksRead == 3;
                results.Add($"3 carti citite: {(test4 ? "PASSED" : "FAILED")}");
                allPassed &= test4;

                // Test 5: IsWorking devine false dupa finalizare
                results.Add("=== TEST 5: IsWorking dupa finalizare ===");
                bool test5 = reader.IsWorking == false;
                results.Add($"IsWorking=false dupa finalizare: {(test5 ? "PASSED" : "FAILED")}");
                allPassed &= test5;

                results.Add("");
                results.Add($"=== REZULTAT FINAL: {(allPassed ? "TOATE TESTELE AU TRECUT" : "UNELE TESTE AU ESUAT")} ===");
            }
            catch (Exception ex)
            {
                results.Add($"EROARE: {ex.Message}");
                allPassed = false;
            }

            return Ok(new { passed = allPassed, results = results });
        }

        /// <summary>
        /// Ruleaza toate testele
        /// </summary>
        [HttpGet("all")]
        public IActionResult TestAll()
        {
            var allResults = new List<object>();

            // Test Book
            var bookResult = TestBook() as OkObjectResult;
            allResults.Add(new { className = "Book", result = bookResult?.Value });

            // Test Library
            var libraryResult = TestLibrary() as OkObjectResult;
            allResults.Add(new { className = "Library", result = libraryResult?.Value });

            // Test Writer
            var writerResult = TestWriter() as OkObjectResult;
            allResults.Add(new { className = "Writer", result = writerResult?.Value });

            // Test Reader
            var readerResult = TestReader() as OkObjectResult;
            allResults.Add(new { className = "Reader", result = readerResult?.Value });

            return Ok(allResults);
        }
    }
}
