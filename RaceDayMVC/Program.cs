var builder = WebApplication.CreateBuilder(args);
// Application startup
// Add MVC services
builder.Services.AddControllersWithViews();

// Add Session services (Required for Part 3 rubric)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); 
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpClient to call your Part 2 API
builder.Services.AddHttpClient("RaceDayApi", client =>
{
    // REPLACE THIS WITH YOUR PART 2 API URL
    client.BaseAddress = new Uri("YOUR_API_URL_HERE");
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();