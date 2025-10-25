using System;
using System.Windows.Forms;
using LibraryManager.Data;
using LibraryManager.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManager.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Load cấu hình
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            // Chuỗi kết nối
            var conn = config.GetConnectionString("DefaultConnection")
                       ?? @"Server=(localdb)\mssqllocaldb;Database=LibraryManagerDb;Trusted_Connection=True;";

            // DI container
            var services = new ServiceCollection();

            // Đăng ký DbContext
            services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(conn));

            // Đăng ký các service
            services.AddScoped<LoanService>();
            services.AddScoped<BookService>();
            services.AddScoped<MemberService>();

            // Đăng ký form
            services.AddSingleton<MainForm>();
            services.AddTransient<LoginForm>(); // dùng transient cho form đăng nhập

            var serviceProvider = services.BuildServiceProvider();

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Resolve LoginForm từ DI
            using var loginForm = serviceProvider.GetRequiredService<LoginForm>();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Login thành công, mở MainForm
                var mainForm = serviceProvider.GetRequiredService<MainForm>();
                Application.Run(mainForm);
            }
        }
    }
}
