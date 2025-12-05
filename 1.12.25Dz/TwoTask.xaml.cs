using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _1._12._25Dz
{
    /// <summary>
    /// Логика взаимодействия для TwoTask.xaml
    /// </summary>
    public partial class TwoTask : Window
    {

        private static Mutex appMutex;


        private readonly SemaphoreSlim connectionSemaphore = new SemaphoreSlim(4);

        private string configuration = "Default Config";

        private readonly ReaderWriterLockSlim configLock = new ReaderWriterLockSlim();

        private const string MutexName = "MyDbAccessAppMutex";


        public TwoTask()
        {
            bool createdNew;
            appMutex = new Mutex(true, MutexName, out createdNew);
            if (!createdNew)
            {
                MessageBox.Show("Другой экземпляр приложения уже запущен.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                Application.Current.Shutdown();
                return;
            }



            InitializeComponent();
        }

        private async void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            AppendLog("Попытка подключения к базе данных...");
            await connectionSemaphore.WaitAsync();
            AppendLog("Подключение установлено. Осталось подключений: " + (4 - (4 - connectionSemaphore.CurrentCount)));

            // Эмуляция работы с базой
            await Task.Delay(2000);

            connectionSemaphore.Release();
            AppendLog("Подключение закрыто. Осталось подключений: " + (4 - connectionSemaphore.CurrentCount));
        }

        private void BtnReadConfig_Click(object sender, RoutedEventArgs e)
        {
            configLock.EnterReadLock();
            try
            {
                txtConfig.Text = configuration;
                AppendLog("Конфигурация прочитана");
            }
            finally
            {
                configLock.ExitReadLock();
            }
        }

        private void BtnWriteConfig_Click(object sender, RoutedEventArgs e)
        {
            string newConfig = $"Обновленная конфигурация {DateTime.Now}";
            configLock.EnterWriteLock();
            try
            {
                configuration = newConfig;
                AppendLog($"Конфигурация обновлена: {newConfig}");
            }
            finally
            {
                configLock.ExitWriteLock();
            }
        }

        private void AppendLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.Text += $"{DateTime.Now:HH:mm:ss} - {message}\n";
            });
        }

        protected override void OnClosed(EventArgs e)
        {
            appMutex?.ReleaseMutex();
            appMutex?.Dispose();
            base.OnClosed(e);
        }
    }




}

