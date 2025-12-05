using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _1._12._25Dz
{

    public partial class MainWindow : Window
    {

        private readonly SemaphoreSlim semaphore = new SemaphoreSlim(3);
        private readonly ReaderWriterLockSlim RW_Lock = new ReaderWriterLockSlim();
        private CancellationTokenSource cts;

        private readonly string File_Path = "data.txt";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnStartTasks_Click(object sender, RoutedEventArgs e)
        {
            btnStartTasks.IsEnabled = false;
            btnClearFile.IsEnabled = false;
            cts = new CancellationTokenSource();

            for (int i = 1; i <= 5; i++)
            {
                int taskId = i;
                _ = Task.Run(() => BackgroundTask(taskId, cts.Token)); //  _ - для игнорирования результата задачи Он показывает, что мы намеренно не ждём завершения задачи и не сохраняем ссылку на неё.
            }
        }

        private async void BtnClearFile_Click(object sender, RoutedEventArgs e)
        {
            await ClearFileAsync();
        }

        private async Task BackgroundTask(int id, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    await semaphore.WaitAsync();

                    try
                    {
                        string message = $"Задача {id} пытается записать в файл.";
                        AppendLog($"{Timestamp()} {message} (захват семафора)");
                        await WriteToFileAsync($"Задача {id} начал запись.");

                     
                        await Task.Delay(1500);

                        await WriteToFileAsync($"Задача {id} завершила запись.");
                        AppendLog($"{Timestamp()} {message} (закончил запись)");
                    }
                    finally
                    {
                        semaphore.Release();
                        AppendLog($"{Timestamp()} Задача {id} освободила семафор");
                    }

                    await Task.Delay(2000);
                }
            }
            catch (OperationCanceledException) { }
        }

        private async Task WriteToFileAsync(string text)
        {
          
            RW_Lock.EnterWriteLock();
            try
            {
                using (var writer = new StreamWriter(File_Path, true))
                {
                    await writer.WriteLineAsync($"{Timestamp()}: {text}");
                }
            }
            finally
            {
                RW_Lock.ExitWriteLock();
            }
        }

        private async Task ClearFileAsync()
        {
            
            await Task.Run(() =>
            {
                RW_Lock.EnterWriteLock();
                try
                {
                    File.WriteAllText(File_Path, string.Empty);
                    AppendLog($"{Timestamp()} Файл очищен");
                }
                finally
                {
                    RW_Lock.ExitWriteLock();
                }
            });
        }

        private void AppendLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                lstLogs.Items.Add(message);
                if (lstLogs.Items.Count > 1000)
                {
                    lstLogs.Items.RemoveAt(0);
                }
            });
        }

        private string Timestamp()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }

        protected override void OnClosed(EventArgs e)
        {
            cts?.Cancel();
            base.OnClosed(e);
        }

        private void BtnTwoTask_Click(object sender, EventArgs e)
        {
            TwoTask twoTask = new TwoTask();
            twoTask.Show();

        }


    }

}
