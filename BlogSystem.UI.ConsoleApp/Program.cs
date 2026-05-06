using BlogSystem.Database;
using BlogSystem.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BlogSystem.UI.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddDbContext<Db>();
            services.AddIdentityCore<ApplicationUser>()
                .AddEntityFrameworkStores<Db>();

            var serviceProvider = services.BuildServiceProvider();

            using
                var scope = serviceProvider.CreateScope();
            var provider = scope.ServiceProvider;

            try
            {
                await SeedData(provider);
                Console.WriteLine("Data seeding completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        static async Task SeedData(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<Db>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            //-----------------------------
            //0. USUWANIE DANYCH (opcjonalnie reset)
            //----------------------

            context.Posts.RemoveRange(context.Posts);
            context.Authors.RemoveRange(context.Authors);
            await context.SaveChangesAsync();

            //---------------------------
            //1. UŻYTKOWNICY (Identity)
            //-----------------------------

            var admin = await userManager.FindByEmailAsync("admin@wp.pl");
            if (admin == null) { throw new Exception("Admin user does not exist."); }

            var user2 = await userManager.FindByEmailAsync("anna@wp.pl");
            if (user2 == null)
            {
                user2 = new ApplicationUser { UserName = "anna@wp.pl", Email = "anna@wp.pl", EmailConfirmed = true, FirstName = "Anna", LastName = "Nowak" };

                await userManager.CreateAsync(user2, "Password123!");
                if (!await userManager.IsInRoleAsync(user2, "Author")) await userManager.AddToRoleAsync(user2, "Author");
            }

            

            // -----------------------------
            //2. AUTORZY
            //-----------------------------
            Author author1 = new Author
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                ApplicationUserId = admin.Id
            };
            Author author2 = new Author
            {
                FirstName = "Anna",
                LastName = "Nowak",
                ApplicationUserId = user2.Id
            };
            Author author3 = new Author
            {
                FirstName = "Marek",
                LastName = "Wiśniewski",
                ApplicationUserId = admin.Id
            };

            await context.Authors.AddRangeAsync(author1, author2, author3);
            await context.SaveChangesAsync();


            //-----------------------------
            //3. POSTY
            //-----------------------------
            var posts = new List<(string title, string content, Author author)> {
                 ("Wydajność ASP.NET Core",
                 "Dzięki Kestrel i optymalnemu pipeline middleware aplikacje osiągają odpowiednią wydajność.",
                 author1),
                 ("Dependency Injection w ASP.NET Core",
                 "Wbudowany DI pozwala łatwo zarządzać zależnościami w aplikacji.",
                 author1),
                 ("Minimal API – uproszczony backend",
                 "Minimal API pozwala tworzyć proste i szybkie usługi HTTP bez nadmiarowego kodu.", author2),
                 ("Pipeline middleware w ASP.NET Core",
                 "Każde żądanie HTTP przechodzi przez skonfigurowany pipeline middleware.",
                 author2),
                 ("Identity – system autoryzacji i uwierzytelniania",
                 "ASP.NET Core Identity zapewnia logowanie, role i autoryzację out-of-the-box.",
                 author3),
                 ("Zastosowania ASP.NET Core w dużych systemach",
                 "Framework sprawdza się w systemach korporacyjnych i produkcyjnych aplikacjach webowych.",
                 author3),
                 ("Kestrel – serwer cross-platformowy",
                 "Dzięki serwerowi Kestrel aplikacje ASP.NET Core mogą działać na Windows, Linux i macOS.",
                 author1),
                 ("Dlaczego warto poznać ASP.NET Core?",
                 "ASP.NET Core jest jednym z głównych frameworków backendowych w ekosystemie .NET.",
                 author2)
                 };
            foreach (var (title, content, author) in posts)
            {
                context.Posts.Add(new Post
                {
                    Title = title,
                    Content = content,
                    Author = author
                });
            }
            await context.SaveChangesAsync();
        }
    }
}
