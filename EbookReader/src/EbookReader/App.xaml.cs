// Author: Mahedee Hasan

using Amazon.DynamoDBv2;
using Amazon.S3;
using EbookReader.Models;
using EbookReader.Services;
using EbookReader.ViewModels;
using EbookReader.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace EbookReader;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var configuration = BuildConfiguration();
        var services = new ServiceCollection();
        ConfigureServices(services, configuration);
        _serviceProvider = services.BuildServiceProvider();

        // Register Syncfusion license if provided
        var licenseKey = configuration["SyncfusionLicenseKey"];
        if (!string.IsNullOrWhiteSpace(licenseKey))
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);
    }

    private static IConfiguration BuildConfiguration()
        => new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
            .Build();

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // ── Settings ──────────────────────────────────────────────
        var awsSettings = configuration.GetSection(AwsSettings.SectionName).Get<AwsSettings>()
            ?? throw new InvalidOperationException("AWS configuration section is missing.");
        services.AddSingleton(awsSettings);

        // ── AWS clients ───────────────────────────────────────────
        var regionName = awsSettings.Region.Trim();
        var region = Amazon.RegionEndpoint.GetBySystemName(regionName);

        services.AddSingleton<IAmazonS3>(
            _ => new AmazonS3Client(awsSettings.AccessKey, awsSettings.SecretKey,
                                    new AmazonS3Config { RegionEndpoint = region, AuthenticationRegion = regionName }));

        services.AddSingleton<IAmazonDynamoDB>(
            _ => new AmazonDynamoDBClient(awsSettings.AccessKey, awsSettings.SecretKey,
                                          new AmazonDynamoDBConfig { RegionEndpoint = region, AuthenticationRegion = regionName }));

        // ── Application services ──────────────────────────────────
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IDynamoDbService, DynamoDbService>();
        services.AddSingleton<IS3Service, S3Service>();

        // ── Login ViewModel ───────────────────────────────────────
        services.AddTransient<LoginViewModel>();

        // ── Window service — all window creation lives here ───────
        services.AddSingleton<IWindowService>(sp => new WindowService(

            showBookshelf: session =>
            {
                var vm = new BookshelfViewModel(
                    session,
                    sp.GetRequiredService<IDynamoDbService>(),
                    sp.GetRequiredService<IWindowService>(),
                    sp.GetRequiredService<IDialogService>());

                var win = new BookshelfWindow { DataContext = vm };
                win.Show();
            },

            showReader: (session, book) =>
            {
                var vm = new ReaderViewModel(
                    session, book,
                    sp.GetRequiredService<IS3Service>(),
                    sp.GetRequiredService<IDynamoDbService>(),
                    sp.GetRequiredService<IDialogService>());

                var win = new ReaderWindow { DataContext = vm };
                win.Show();
            }
        ));
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var vm  = _serviceProvider.GetRequiredService<LoginViewModel>();
        var win = new LoginWindow { DataContext = vm };
        vm.RequestClose += (_, _) => win.Close();
        win.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();
        base.OnExit(e);
    }
}
