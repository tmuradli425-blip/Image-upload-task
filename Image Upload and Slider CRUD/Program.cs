using Image_Upload_and_Slider_CRUD.DAL;
using Microsoft.EntityFrameworkCore;

namespace Image_Upload_and_Slider_CRUD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            var app = builder.Build();
           
            app.MapControllerRoute(
                 name: "Areas",
                 pattern: "{area:exists}/{controller=Home}/{action=index}/{Id?}");


            app.MapControllerRoute(
                name: "Default",
                pattern: "{controller=Home}/{action=index}/{Id?}");
           app.UseStaticFiles();

            app.Run();
        }
    }
}
