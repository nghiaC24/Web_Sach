using Microsoft.EntityFrameworkCore;
using Web_Sach.Data;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Thêm dịch vụ Controller (hỗ trợ cả API và Views)
builder.Services.AddControllersWithViews();

// 2. Cấu hình Swagger (Yêu cầu của đề bài để kiểm tra API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Cấu hình DbContext kết nối SQL Server (Sử dụng chuỗi kết nối DefaultConnection trong appsettings.json)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Cấu hình CORS (Bắt buộc để jQuery AJAX gọi được API mà không bị lỗi bảo mật)
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Cấu hình HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Bật giao diện Swagger khi chạy debug
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// --- QUAN TRỌNG: Cấu hình để chạy giao diện HTML ---
// Dòng này giúp tự động tìm file index.html trong wwwroot để làm trang chủ
app.UseDefaultFiles();
// Dòng này cho phép truy cập các file tĩnh trong wwwroot (html, css, js)
app.UseStaticFiles();

app.UseRouting();

// 5. Kích hoạt CORS (Phải đặt trước Authorization)
app.UseCors("AllowAll");

app.UseAuthorization();

// 6. Map các Route cho API và MVC
app.MapControllers(); // Nhận diện các [ApiController]

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();