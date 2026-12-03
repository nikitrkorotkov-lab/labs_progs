using System;
using System.Windows.Forms;

namespace labs_prog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeExceptionLogging();
            InitializeStatusBar();
            InitializeMainMenu();
            InitializeAirLoggerDb();
            InitializeAirLoggerEf();
        }

        /// <summary>Требование п.1: обработанные исключения фиксируются на главной
        /// форме в TextBox и в текстовом файле с датой/временем, сообщением и стеком.</summary>
        private void InitializeExceptionLogging()
        {
            ExceptionLogger.Initialize(txtGlobalExceptions, "exceptions_log.txt");
        }

        /// <summary>Требование п.3: строка статуса с индикатором процесса,
        /// его наименованием и текущими системными датой/временем.</summary>
        private void InitializeStatusBar()
        {
            AppStatus.Changed += OnAppStatusChanged;

            timerClock.Interval = 1000;
            timerClock.Tick += (s, e) =>
                statusDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timerClock.Start();
            statusDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            statusProcessName.Text = "Ожидание";
            statusProgress.Style = ProgressBarStyle.Continuous;
            statusProgress.Value = 0;
        }

        private void OnAppStatusChanged(string processName, int percent)
        {
            void Update()
            {
                statusProcessName.Text = processName;
                if (percent < 0)
                {
                    statusProgress.Style = ProgressBarStyle.Marquee;
                }
                else
                {
                    statusProgress.Style = ProgressBarStyle.Continuous;
                    statusProgress.Value = Math.Max(0, Math.Min(100, percent));
                }
            }

            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke((Action)Update);
            else Update();
        }

        /// <summary>Требование п.3: навигация по формам лабораторных работ
        /// выполняется через главное меню (MenuStrip), а не только через вкладки.</summary>
        private void InitializeMainMenu()
        {
            menuLab1.Click += (s, e) => tabControl.SelectedTab = tabLab1;
            menuLab2.Click += (s, e) => tabControl.SelectedTab = tabLab2;
            menuLab3.Click += (s, e) => tabControl.SelectedTab = tabLab3;
            menuLab4.Click += (s, e) => tabControl.SelectedTab = tabLab4;
            menuLab5.Click += (s, e) => tabControl.SelectedTab = tabLab5;

            menuExit.Click += (s, e) => Close();
        }

        /// <summary>ЛР2 (вариант 12): вкладка «БД AirLogger» с поиском, сортировкой и фильтрацией.</summary>
        private void InitializeAirLoggerDb()
        {
            var page = new TabPage("БД AirLogger (ЛР2)");
            page.Controls.Add(new Views.AirLoggerDbControl { Dock = DockStyle.Fill });
            tabControl.TabPages.Add(page);

            var item = new ToolStripMenuItem("БД AirLogger (ЛР2, вариант 12)");
            item.Click += (s, e) => tabControl.SelectedTab = page;
            menuLabs.DropDownItems.Add(item);
        }

        /// <summary>ЛР3 (вариант 12): клиент AirLogger на Entity Framework (Code First),
        /// подключение настраивается JSON-файлом appsettings.json.</summary>
        private void InitializeAirLoggerEf()
        {
            var page = new TabPage("БД AirLogger EF (ЛР3)");
            page.Controls.Add(new Views.AirLoggerEfControl { Dock = DockStyle.Fill });
            tabControl.TabPages.Add(page);

            var item = new ToolStripMenuItem("БД AirLogger EF (ЛР3, вариант 12)");
            item.Click += (s, e) => tabControl.SelectedTab = page;
            menuLabs.DropDownItems.Add(item);
        }
    }
}
