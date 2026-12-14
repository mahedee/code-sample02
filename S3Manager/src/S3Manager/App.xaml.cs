// Author: Mahedee Hasan

using Amazon.S3;
using S3Manager.Models;
using S3Manager.Services;
using S3Manager.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace S3Manager;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var configuration = BuildConfiguration();
        var services = new ServiceCollection();
        ConfigureServices(services, configuration);
        _serviceProvider = services.BuildServiceProvider();
    }

    private static IConfiguration BuildConfiguration()
        => new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
            .Build();

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        var awsSettings = configuration.GetSection(AwsSettings.SectionName).Get<AwsSettings>()
            ?? throw new InvalidOperationException("AWS configuration section is missing from appsettings.json.");
        services.AddSingleton(awsSettings);

        // AWS S3 client
        var s3Config = new AmazonS3Config
        {
            RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(awsSettings.Region.Trim()),
            AuthenticationRegion = awsSettings.Region.Trim()
        };
        services.AddSingleton<IAmazonS3>(
            _ => new AmazonS3Client(awsSettings.AccessKey, awsSettings.SecretKey, s3Config));

        // Application services
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IFileDialogService, FileDialogService>();
        services.AddSingleton<IS3Service, S3Service>();

        // ViewModels
        services.AddTransient<BucketLevelOperationsViewModel>();
        services.AddTransient<ObjectLevelOperationsViewModel>();
        services.AddTransient<MainViewModel>();

        // Window service — delegates keep Views out of the service layer
        services.AddSingleton<IWindowService>(sp => new WindowService(
            showBucketLevelOperations: () =>
            {
                var vm = sp.GetRequiredService<BucketLevelOperationsViewModel>();
                var win = new Views.BucketLevelOperationsWindow { DataContext = vm };
                vm.RequestClose += (_, _) => win.Close();
                win.Show();
            },
            showObjectLevelOperations: () =>
            {
                var vm = sp.GetRequiredService<ObjectLevelOperationsViewModel>();
                var win = new Views.ObjectLevelOperationsWindow { DataContext = vm };
                vm.RequestClose += (_, _) => win.Close();
                win.Show();
            }));
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new Views.MainWindow
        {
            DataContext = _serviceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();
        base.OnExit(e);
    }
}
