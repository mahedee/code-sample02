using Amazon;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using PodcastManager.Web.Data;
using PodcastManager.Web.Data.Repositories;
using PodcastManager.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var parameterStoreSection = builder.Configuration.GetSection("ParameterStore");
var rdsServerPath = parameterStoreSection["RdsServerPath"];
var rdsDatabasePath = parameterStoreSection["RdsDatabasePath"];
var rdsUsernamePath = parameterStoreSection["RdsUsernamePath"];
var rdsPasswordPath = parameterStoreSection["RdsPasswordPath"];

if (!builder.Environment.IsDevelopment() &&
    !string.IsNullOrWhiteSpace(rdsServerPath) &&
    !string.IsNullOrWhiteSpace(rdsDatabasePath) &&
    !string.IsNullOrWhiteSpace(rdsUsernamePath) &&
    !string.IsNullOrWhiteSpace(rdsPasswordPath))
{
    try
    {
        var awsRegion = builder.Configuration["AWS:Region"] ?? "us-east-2";
        var regionEndpoint = RegionEndpoint.GetBySystemName(awsRegion);

        using var ssmClient = new AmazonSimpleSystemsManagementClient(regionEndpoint);

        var rdsServer = await GetParameterValueAsync(ssmClient, rdsServerPath);
        var rdsDatabase = await GetParameterValueAsync(ssmClient, rdsDatabasePath);
        var rdsUsername = await GetParameterValueAsync(ssmClient, rdsUsernamePath);
        var rdsPassword = await GetParameterValueAsync(ssmClient, rdsPasswordPath);

        var sqlServerConnectionString =
            $"Server={rdsServer},1433;Database={rdsDatabase};User Id={rdsUsername};Password={rdsPassword};TrustServerCertificate=True;Encrypt=True;MultipleActiveResultSets=True;";

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(sqlServerConnectionString));
    }
    catch
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
    }
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddScoped<IPodcastRepository, PodcastRepository>();
builder.Services.AddScoped<IEpisodeRepository, EpisodeRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();

builder.Services.AddScoped<IPodcastService, PodcastService>();
builder.Services.AddScoped<IEpisodeService, EpisodeService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddSingleton<CommentRepository>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IMediaStorageService, MediaStorageService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

var configuredConnectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
var failFastOnDatabaseStartupError =
    app.Configuration.GetValue<bool?>("Startup:FailFastOnDatabaseError") ?? app.Environment.IsDevelopment();

if (IsLocalDatabase(configuredConnectionString))
{
    await RunDatabaseStartupTaskAsync(
        app,
        "Apply local database migrations",
        () => EnsureDatabaseMigratedAsync(app),
        failFastOnDatabaseStartupError);
}
await RunDatabaseStartupTaskAsync(
    app,
    "Ensure Identity schema",
    () => EnsureIdentitySchemaAsync(app),
    failFastOnDatabaseStartupError);

await RunDatabaseStartupTaskAsync(
    app,
    "Ensure Episode approval schema",
    () => EnsureEpisodeApprovalSchemaAsync(app),
    failFastOnDatabaseStartupError);

await RunDatabaseStartupTaskAsync(
    app,
    "Seed Identity roles",
    () => SeedIdentityRolesAsync(app, app.Configuration),
    failFastOnDatabaseStartupError);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

static async Task<string> GetParameterValueAsync(IAmazonSimpleSystemsManagement client, string parameterName)
{
    var response = await client.GetParameterAsync(new GetParameterRequest
    {
        Name = parameterName,
        WithDecryption = true
    });

    return response.Parameter?.Value ?? throw new InvalidOperationException($"Parameter '{parameterName}' was returned without a value.");
}

static async Task SeedIdentityRolesAsync(WebApplication app, IConfiguration configuration)
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    try
    {
        string[] roles = ["Podcaster", "Listener", "Viewer", "Admin"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var podcasterEmails = configuration.GetSection("RoleBootstrap:PodcasterEmails").Get<string[]>() ?? [];
        var adminEmails = configuration.GetSection("RoleBootstrap:AdminEmails").Get<string[]>() ?? [];

        foreach (var email in podcasterEmails)
        {
            await AssignRoleIfUserExistsAsync(userManager, email, "Podcaster");
        }

        foreach (var email in adminEmails)
        {
            await AssignRoleIfUserExistsAsync(userManager, email, "Admin");
        }

    }
    catch (SqlException exception) when (exception.Number == 208)
    {
        return;
    }
}

static async Task AssignRoleIfUserExistsAsync(UserManager<IdentityUser> userManager, string email, string role)
{
    if (string.IsNullOrWhiteSpace(email))
    {
        return;
    }

    var user = await userManager.FindByEmailAsync(email);
    if (user is null)
    {
        return;
    }

    if (!await userManager.IsInRoleAsync(user, role))
    {
        await userManager.AddToRoleAsync(user, role);
    }
}

static async Task EnsureIdentitySchemaAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    const string identitySchemaSql = """
IF OBJECT_ID(N'[AspNetRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'[AspNetUsers]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'[AspNetRoleClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'[AspNetUserClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'[AspNetUserLogins]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'[AspNetUserRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'[AspNetUserTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'RoleNameIndex' AND object_id = OBJECT_ID(N'[AspNetRoles]'))
BEGIN
    CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'EmailIndex' AND object_id = OBJECT_ID(N'[AspNetUsers]'))
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UserNameIndex' AND object_id = OBJECT_ID(N'[AspNetUsers]'))
BEGIN
    CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
END;
""";

    await dbContext.Database.ExecuteSqlRawAsync(identitySchemaSql);
}

static async Task EnsureDatabaseMigratedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();
}

static async Task EnsureEpisodeApprovalSchemaAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    const string approvalSchemaSql = """
IF OBJECT_ID(N'[Episodes]', N'U') IS NOT NULL
   AND COL_LENGTH(N'[Episodes]', N'IsApproved') IS NULL
BEGIN
    ALTER TABLE [Episodes]
    ADD [IsApproved] bit NOT NULL CONSTRAINT [DF_Episodes_IsApproved] DEFAULT(1);
END;
""";

    await dbContext.Database.ExecuteSqlRawAsync(approvalSchemaSql);
}

static bool IsLocalDatabase(string connectionString) =>
    connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase) ||
    connectionString.Contains("localhost", StringComparison.OrdinalIgnoreCase);

static async Task RunDatabaseStartupTaskAsync(
    WebApplication app,
    string taskName,
    Func<Task> action,
    bool failFast)
{
    try
    {
        await action();
    }
    catch (Exception exception) when (IsDatabaseStartupException(exception))
    {
        if (failFast)
        {
            throw;
        }

        app.Logger.LogError(
            exception,
            "Database startup task '{TaskName}' failed. Continuing startup because fail-fast is disabled.",
            taskName);
    }
}

static bool IsDatabaseStartupException(Exception exception)
{
    for (var current = exception; current is not null; current = current.InnerException)
    {
        if (current is SqlException or TimeoutException)
        {
            return true;
        }
    }

    return false;
}
