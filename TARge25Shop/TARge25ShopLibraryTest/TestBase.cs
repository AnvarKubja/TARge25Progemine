using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.ServiceInterface.Library;
using TARge25Shop.Data;

namespace TARge25Shop.LibraryTest
{
    // Andmete isoleerimine: xUnit loob iga testi jaoks uue klassi eksemplari
    // ja iga eksemplar saab unikaalse nimega InMemory andmebaasi.
    public abstract class TestBase : IDisposable
    {
        private readonly ServiceProvider _provider;

        protected TestBase()
        {
            var services = new ServiceCollection();
            var databaseName = Guid.NewGuid().ToString();

            services.AddDbContext<TARge25ShopContext>(options => options
                .UseInMemoryDatabase(databaseName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<IReaderServices, ReaderServices>();
            services.AddScoped<ILoanServices, LoanServices>();

            _provider = services.BuildServiceProvider();
        }

        protected T Svc<T>() where T : notnull
        {
            return _provider.GetRequiredService<T>();
        }

        public void Dispose()
        {
            _provider.Dispose();
        }
    }
}