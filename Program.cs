// ===== SHARED infrastructure (caretaker: Member 1) =====

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Rattil.Data;
using Rattil.Data.Repositories;
using Rattil.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. MVC (controllers + Razor views)
// ---------------------------------------------------------------------------
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------------------------
// 2. Authentication & Authorization
//    We use simple, transparent cookie authentication. When a user logs in we
//    issue a cookie that carries their identity + role. Three roles exist:
//    "Student" (learners), "Teacher" (create/manage teaching content) and
//    "Admin" (full control, incl. managing users). Guests browse without an account.
// ---------------------------------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;                    // JavaScript cannot read the auth cookie
        options.Cookie.SameSite = SameSiteMode.Lax;        // not sent on cross-site requests
        // On a public HTTPS deployment set this to Always so the cookie is only ever sent over
        // HTTPS. It is left as SameAsRequest so the app also works over plain HTTP on localhost
        // for this assignment (see the security notes in README.md).
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = "Rattil.Auth";
    });

builder.Services.AddAuthorization(options =>
{
    // The management area is for staff — administrators and teachers.
    options.AddPolicy("StaffOnly", policy => policy.RequireRole("Admin", "Teacher"));
});

builder.Services.AddHttpContextAccessor();

// Rate limiting: throttle login attempts per client IP so an attacker cannot
// brute-force passwords with unlimited guesses. Applied to the login POST via
// the [EnableRateLimiting("login")] attribute.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,                       // max 5 attempts...
                Window = TimeSpan.FromSeconds(30),     // ...per 30 seconds, per IP
                QueueLimit = 0
            }));
});

// ---------------------------------------------------------------------------
// 3. Data-access layer (ADO.NET repositories) + services
//    Db is a thin factory that hands out SQL Server connections.
//    Each repository owns the SQL for one part of the schema.
// ---------------------------------------------------------------------------
builder.Services.AddSingleton<Db>();
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddScoped<FileUploadService>();
builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<LessonRepository>();
builder.Services.AddScoped<QuizRepository>();
builder.Services.AddScoped<ProgressRepository>();
builder.Services.AddScoped<SelfAssessmentRepository>();
builder.Services.AddScoped<MediaRepository>();
builder.Services.AddScoped<DailyContentRepository>();

// Chatbot: a typed HttpClient that talks to the NVIDIA AI API.
builder.Services.AddHttpClient<ChatService>();

// Let AJAX requests send the anti-forgery token in this header (used by the chat widget).
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

builder.Services.AddScoped<FeedbackRepository>();
builder.Services.AddScoped<ChatMessageRepository>();
builder.Services.AddScoped<CertificateRepository>();
builder.Services.AddScoped<LiveClassRepository>();
builder.Services.AddScoped<GamificationService>();
builder.Services.AddScoped<BadgeService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddSingleton<Loc>();

// Real-time signalling for the live-class video rooms (WebRTC offer/answer/ICE + chat).
builder.Services.AddSignalR();

// Interface localization (English / Arabic / Malay), selected via a cookie.
var supportedCultures = new[] { "en", "ar", "ms" };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
});

// Render non-Latin text (Arabic) as normal UTF-8 instead of numeric HTML entities.
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(options =>
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

var app = builder.Build();

// ---------------------------------------------------------------------------
// 4. Create the database, tables and seed data on first run.
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    initializer.Initialize();
}

// ---------------------------------------------------------------------------
// 5. HTTP request pipeline
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRequestLocalization();   // applies the chosen language (English / Arabic / Malay)
app.UseStaticFiles();
app.UseRouting();

app.UseRateLimiter();      // enforces the login throttling policy

app.UseAuthentication();   // works out WHO the user is (reads the cookie)
app.UseAuthorization();    // works out WHAT they are allowed to do (roles)

// Admin area route (e.g. /Admin/Lessons, /Admin/Users) comes first so it wins
// for any URL that starts with an area name.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Live-class signalling hub (WebRTC peers exchange connection-setup messages here).
app.MapHub<Rattil.Hubs.LiveClassHub>("/hubs/liveclass");

app.Run();
