using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;
using TARge25Shop.Data;

namespace TARge25Shop.LibraryTest
{
    public class LibraryServicesTests : TestBase
    {
        // X1: kontrollib, et uus raamat salvestatakse ja on laenutamiseks saadaval.
        [Theory]
        [InlineData("Tarkvara testimine", "Mari Tamm", 2020)]
        [InlineData("Andmebaaside alused", "Jaan Kask", 2010)]
        public async Task Should_CreateBook_WithProvidedValues(string title, string author, int publishedYear)
        {
            //arrange
            var dto = MockBookData(title, author, publishedYear);

            //act
            var result = await Svc<IBookServices>().Create(dto);
            var savedBook = await Svc<IBookServices>().DetailAsync(result.Id);

            //assert
            Assert.NotNull(savedBook);
            Assert.Equal(title, savedBook.Title);
            Assert.Equal(author, savedBook.Author);
            Assert.Equal(publishedYear, savedBook.PublishedYear);
            Assert.True(savedBook.IsAvailable);
        }

        // X2: kontrollib, et ilmumisaasta 2020 päring tagastab ainult selle aasta raamatud.
        [Fact]
        public async Task ShouldGet_SearchByPublishedYear_WhenReturnsOnlyRequestedYear()
        {
            //arrange
            await SeedLibraryAsync();

            //act
            var result = await Svc<IBookServices>().Search(2020, null, false);

            //assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, book => book.Title == "Tarkvara testimine");
            Assert.Contains(result, book => book.Title == "Veebirakendused");
            Assert.DoesNotContain(result, book => book.Title == "Andmebaaside alused");
        }

        // X3: kontrollib pealkirja järgi otsimist, kui raamat on olemas ja kui ei ole.
        [Theory]
        [InlineData("Andmebaaside alused", true)]
        [InlineData("Puuduv pealkiri", false)]
        public async Task Should_ReturnBook_WhenSearchedByTitle(string title, bool objectExists)
        {
            //arrange
            await SeedLibraryAsync();

            //act
            var result = await Svc<IBookServices>().Search(null, title, false);

            //assert
            if (objectExists)
            {
                var book = Assert.Single(result);
                Assert.Equal("Jaan Kask", book.Author);
            }
            else
            {
                Assert.Empty(result);
            }
        }

        // X4: ILoanServices liideses puudub eraldi aktiivsete laenutuste meetod,
        // seega kontrollime GetAll tulemuses ReturnDate väärtust.
        [Fact]
        public async Task ShouldGet_ActiveLoans_WhenReturnDateIsNull()
        {
            //arrange
            var reader = await Svc<IReaderServices>().Create(MockReaderData());
            var firstBook = await Svc<IBookServices>().Create(MockBookData());
            var secondBook = await Svc<IBookServices>().Create(MockBookData("Veebirakendused", "Liis Saar"));
            var returned = await Svc<ILoanServices>().Create(MockLoanData(firstBook.Id, reader.Id));
            var active = await Svc<ILoanServices>().Create(MockLoanData(secondBook.Id, reader.Id));
            await Svc<ILoanServices>().ReturnBook(returned.Id);

            //act
            var result = await Svc<ILoanServices>().GetAll();

            //assert
            var loan = Assert.Single(result, x => x.ReturnDate == null);
            Assert.Equal(active.Id, loan.Id);
        }

        // X5: kontrollib, et raamatu pealkirja muutmine salvestub andmebaasi.
        [Fact]
        public async Task Should_UpdateBook_WhenTitleIsChanged()
        {
            //arrange
            var created = await Svc<IBookServices>().Create(MockBookData("Vana pealkiri"));
            var dto = MockBookData("Uus pealkiri");
            dto.Id = created.Id;

            //act
            await Svc<IBookServices>().Update(dto);
            var result = await Svc<IBookServices>().DetailAsync(created.Id);

            //assert
            Assert.NotNull(result);
            Assert.Equal("Uus pealkiri", result.Title);
        }

        // X6: kontrollib, et tagastamisel lisatakse kuupäev ja raamat muutub saadavaks.
        [Fact]
        public async Task Should_MakeBookAvailable_WhenReturnBook()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(MockBookData());
            var reader = await Svc<IReaderServices>().Create(MockReaderData());
            var loan = await Svc<ILoanServices>().Create(MockLoanData(book.Id, reader.Id));

            //act
            var result = await Svc<ILoanServices>().ReturnBook(loan.Id);
            var returnedBook = await Svc<IBookServices>().DetailAsync(book.Id);

            //assert
            Assert.NotNull(result);
            Assert.NotNull(result.ReturnDate);
            Assert.NotNull(returnedBook);
            Assert.True(returnedBook.IsAvailable);
        }

        // X7: kontrollib, et uus lugeja salvestub ja on tunnuse järgi leitav.
        [Fact]
        public async Task ShouldGet_GetByIdReader_WhenReturnsEqual()
        {
            //arrange
            var dto = MockReaderData();
            var reader = await Svc<IReaderServices>().Create(dto);

            //act
            var result = await Svc<IReaderServices>().DetailAsync(reader.Id);

            //assert
            Assert.NotNull(result);
            Assert.Equal(reader.Id, result.Id);
            Assert.Equal(dto.Email, result.Email);
        }

        // X8: kontrollib, et aktiivse laenutusega raamatut ei kustutata.
        [Fact]
        public async Task ShouldNot_DeleteBook_WhenBookHasActiveLoan()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(MockBookData());
            var reader = await Svc<IReaderServices>().Create(MockReaderData());
            await Svc<ILoanServices>().Create(MockLoanData(book.Id, reader.Id));

            //act & assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => Svc<IBookServices>().Delete(book.Id));

            Assert.Contains("laenutused", exception.Message);
            Assert.NotNull(await Svc<IBookServices>().DetailAsync(book.Id));
        }

        // X8: kontrollib, et laenutusteta raamatut saab kustutada.
        [Fact]
        public async Task Should_DeleteBook_WhenBookHasNoLoans()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(MockBookData("Kustutatav raamat"));

            //act
            var delete = await Svc<IBookServices>().Delete(book.Id);
            var details = await Svc<IBookServices>().DetailAsync(book.Id);

            //assert
            Assert.NotNull(delete);
            Assert.Null(details);
        }

        // X9: kontrollib, et lugeja vaates on ainult tema aktiivsed ja tagastatud laenutused.
        [Fact]
        public async Task ShouldGet_GetByReader_WhenReturnsOnlySelectedReadersLoans()
        {
            //arrange
            var firstReader = await Svc<IReaderServices>().Create(MockReaderData());
            var secondReader = await Svc<IReaderServices>().Create(
                MockReaderData("Teine lugeja", "teine@example.test"));

            var firstBook = await Svc<IBookServices>().Create(MockBookData());
            var secondBook = await Svc<IBookServices>().Create(MockBookData("Aktiivne raamat", "Jaan Kask", 2010));
            var thirdBook = await Svc<IBookServices>().Create(MockBookData("Teise lugeja raamat", "Liis Saar"));

            var returnedLoan = await Svc<ILoanServices>().Create(MockLoanData(firstBook.Id, firstReader.Id));
            await Svc<ILoanServices>().ReturnBook(returnedLoan.Id);
            await Svc<ILoanServices>().Create(MockLoanData(secondBook.Id, firstReader.Id));
            await Svc<ILoanServices>().Create(MockLoanData(thirdBook.Id, secondReader.Id));

            //act
            var result = await Svc<ILoanServices>().GetByReader(firstReader.Id);

            //assert
            Assert.Equal(2, result.Count);
            Assert.All(result, loan => Assert.Equal(firstReader.Id, loan.ReaderId));
            Assert.Contains(result, loan => loan.ReturnDate is null);
            Assert.Contains(result, loan => loan.ReturnDate is not null);
        }

        // X12: kontrollib, et laenutuse võõrvõtmed ja navigatsiooniomadused on õiged.
        [Fact]
        public async Task Should_HaveCorrectRelations_WhenCreateLoan()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(MockBookData());
            var reader = await Svc<IReaderServices>().Create(MockReaderData());
            var created = await Svc<ILoanServices>().Create(MockLoanData(book.Id, reader.Id));
            var db = Svc<TARge25ShopContext>();

            //act
            var result = await db.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .SingleAsync(x => x.Id == created.Id);

            //assert
            Assert.Equal(book.Id, result.BookId);
            Assert.Equal(reader.Id, result.ReaderId);
            Assert.Equal(book.Title, result.Book.Title);
            Assert.Equal(reader.FullName, result.Reader.FullName);
        }


        // Abimeetodid
        private async Task SeedLibraryAsync()
        {
            var db = Svc<TARge25ShopContext>();
            var books = MockBooks();
            var reader = new Reader { FullName = "Kati Kask", Email = "kati.kask@example.test" };
            db.Books.AddRange(books);
            db.Readers.Add(reader);
            db.Loans.Add(new Loan { Book = books[1], Reader = reader, ReturnDate = null });
            await db.SaveChangesAsync();
        }

        private BookDto MockBookData(
            string title = "Tarkvara testimine",
            string author = "Mari Tamm",
            int publishedYear = 2020)
        {
            return new BookDto
            {
                Title = title,
                Author = author,
                PublishedYear = publishedYear,
                IsAvailable = true
            };
        }

        private ReaderDto MockReaderData(
            string fullName = "Kati Kask",
            string email = "kati.kask@example.test")
        {
            return new ReaderDto
            {
                FullName = fullName,
                Email = email
            };
        }

        private LoanDto MockLoanData(int bookId, int readerId)
        {
            return new LoanDto
            {
                Bookid = bookId,
                ReaderId = readerId
            };
        }

        private List<Book> MockBooks()
        {
            return new List<Book>
            {
                new()
                {
                    Title = "Tarkvara testimine",
                    Author = "Mari Tamm",
                    PublishedYear = 2020,
                    IsAvailable = true
                },
                new()
                {
                    Title = "Andmebaaside alused",
                    Author = "Jaan Kask",
                    PublishedYear = 2010,
                    IsAvailable = false
                },
                new()
                {
                    Title = "Veebirakendused",
                    Author = "Liis Saar",
                    PublishedYear = 2020,
                    IsAvailable = true
                }
            };
        }
    }
}