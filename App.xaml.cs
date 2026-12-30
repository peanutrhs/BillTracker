using BillTracker.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Windows;

namespace BillTracker
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>

    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;
        public App()
        {

            var assemblies = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll")
                .Select(Assembly.LoadFrom)
                .ToArray();
            ServiceCollection serviceCollection = new();
            serviceCollection.Scan(x => x
            .FromAssemblies(assemblies)
            .AddClasses()
            .AsSelfWithInterfaces()
            .WithSingletonLifetime());
            serviceCollection.AddSingleton((sp) => Current.Dispatcher);
            _serviceProvider = serviceCollection.BuildServiceProvider();

        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var splashPresenter = _serviceProvider.GetRequiredService<SplashPresenter>();

            await splashPresenter.ShowSplashAsync(maximumSpashTime: TimeSpan.FromSeconds(5), 
                doHeavyWorkAsyncCallback: async cancellationToken =>
            {
                Debug.Assert(Thread.CurrentThread != Current.Dispatcher.Thread,
                    "Background work needs to be done...on the background thread.");
                for (var i = 0; i < 50; i++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    await Task.Delay(50, cancellationToken);
                }
            },cancellationToken:CancellationToken.None);
        }
    }



}


