using DinkToPdf;
using DinkToPdf.Contracts;
using QuestPDF.Infrastructure;
using wahab.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

// Program.cs


QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<IServiceregister,ServiceRegister>();
builder.Services.AddScoped<IAccRepo,AccRepo>();
builder.Services.AddScoped<IProfileRepo,ProfileRepo>();
builder.Services.AddScoped<IProfileservice,Profileservice>();
builder.Services.AddScoped<SentOtp>();
builder.Services.AddScoped<VerifyOtp>();
builder.Services.AddScoped<IServiceAPI,ServiceAPI>();
builder.Services.AddScoped<PDFService>();
builder.Services.AddSingleton<IConverter, SynchronizedConverter>(
    provider => new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IViewRenderService, ViewRenderService>();


builder.Services.AddAuthentication("mycookieAuth").AddCookie("mycookieAuth",options =>
{
    options.LoginPath="/Home/Login";
});

builder.Services.AddHttpClient<ServiceAPI>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<OracleRequestLoggingMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
