var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// --- VỊ TRÍ 1: Thêm dịch vụ Session (BẮT BUỘC để phân quyền) ---
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
// -----------------------------------------------------------

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// --- VỊ TRÍ 2: Kích hoạt Session (Phải nằm sau UseRouting) ---
app.UseSession();
// -----------------------------------------------------------

app.UseAuthorization();

// 1. Định nghĩa riêng cho SHOP (Giữ nguyên của bạn)
app.MapControllerRoute(
    name: "product",
    pattern: "Product/{action=Index}/{id?}",
    defaults: new { controller = "Product" });

// 2. Định nghĩa riêng cho HOME (Giữ nguyên của bạn)
app.MapControllerRoute(
    name: "home",
    pattern: "Home/{action=Index}/{id?}",
    defaults: new { controller = "Home" });

// 3. Mặc định khi mở web là trang Welcome (Giữ nguyên của bạn)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Welcome}/{id?}");

app.Run();