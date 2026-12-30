using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace BillTracker
{
   
    public sealed class SplashPresenter
    {
        private readonly SplashWindow _splashApp;
        private readonly MainWindow _mainWindow;
        private readonly Dispatcher _dispatcher;
        public SplashPresenter(SplashWindow splashApp, MainWindow mainWindow, Dispatcher dispatcher)
        {
            _splashApp = splashApp;
            _mainWindow = mainWindow;
            _dispatcher = dispatcher;
        }
        internal async Task ShowSplashAsync(TimeSpan maximumSpashTime, 
            Func<CancellationToken,Task>doHeavyWorkAsyncCallback,CancellationToken cancellationToken)
        {
            var minimumWaitCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _splashApp.Closing += (sender, e) =>
            {
                minimumWaitCancellationTokenSource.Cancel();
                _mainWindow.Show();
            };
            _splashApp.Show();

            Task maximumWaitTask = Task
                .Delay(maximumSpashTime, minimumWaitCancellationTokenSource.Token)
                .ContinueWith(t =>
                {
                    _dispatcher.Invoke(() => {
                        _splashApp.Close();
                    });
                    
                }, 
                TaskContinuationOptions.OnlyOnRanToCompletion);

            await Task.Run(async () =>
            {
                Debug.Assert(
                    Thread.CurrentThread != _dispatcher.Thread,
                  "Background work needs to be donw...on the background thread.");
                await doHeavyWorkAsyncCallback.
                Invoke(cancellationToken)
                .ConfigureAwait(false);
            }, cancellationToken);





            //await doHeavyWorkAsyncCallback
            //    .Invoke(cancellationToken)
            //    .ConfigureAwait(false);
           
                _splashApp.WindowStyle = System.Windows.WindowStyle.ToolWindow;
           

                
         

            try
            {
                await maximumWaitTask;
                //await maximumWaitTask;
            }
            catch (OperationCanceledException)
            {

                throw;
            }
        }
    }

    public sealed class MainWindowPresenter:MainWindow
    {
        private readonly MainWindow _window;
        private readonly Dispatcher _dispatcher;
        public MainWindowPresenter(MainWindow window, Dispatcher dispatcher)
        {
            _window = window;
            _dispatcher = dispatcher;
        }
    }
}
