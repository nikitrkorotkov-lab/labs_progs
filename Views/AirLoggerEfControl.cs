using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using labs_prog.Services.AirLoggerEf;

namespace labs_prog.Views
{
    /// <summary>Вкладка ЛР3: подключение к БД AirLogger через Entity Framework (Code First),
    /// конфигурация из JSON, просмотр таблиц и запись исключений в БД в реальном времени.</summary>
    public class AirLoggerEfControl : UserControl
    {
        private DbConfig _cfg;
        private AirLoggerEfService _svc;
        private Action<Exception> _writer;
        private TabControl _tabs;
        private volatile int _formIndex;
        private int _generated;

        private readonly TextBox txtConfig = new TextBox { ReadOnly = true, Width = 620 };
        private readonly Button btnOpenCfg = new Button { Text = "Открыть appsettings.json", AutoSize = true };
        private readonly Button btnReloadCfg = new Button { Text = "Перечитать конфиг", AutoSize = true };
        private readonly Button btnConnect = new Button { Text = "Подключиться / создать БД (Code First)", AutoSize = true };
        private readonly Button btnSeed = new Button { Text = "Тестовые данные", AutoSize = true };
        private readonly CheckBox chkRealtime = new CheckBox
        {
            Text = "Писать исключения в БД в реальном времени", AutoSize = true, Margin = new Padding(12, 6, 3, 0)
        };
        private readonly Button btnGenerate = new Button { Text = "Сгенерировать исключение", AutoSize = true };
        private readonly ComboBox cmbTable = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly Button btnRefresh = new Button { Text = "Обновить", AutoSize = true };
        private readonly DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            BackgroundColor = SystemColors.Window
        };
        private readonly Label lblStatus = new Label
        {
            Dock = DockStyle.Bottom, AutoSize = false, Height = 44, ForeColor = Color.Firebrick, Padding = new Padding(4)
        };

        public AirLoggerEfControl()
        {
            BuildUi();
            LoadConfig();
        }

        private void BuildUi()
        {
            var rowConfig = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            rowConfig.Controls.Add(new Label { Text = "Конфигурация (JSON):", AutoSize = true, Margin = new Padding(3, 6, 3, 0) });
            rowConfig.Controls.Add(txtConfig);
            rowConfig.Controls.Add(btnOpenCfg);
            rowConfig.Controls.Add(btnReloadCfg);

            var rowActions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            rowActions.Controls.Add(btnConnect);
            rowActions.Controls.Add(btnSeed);
            rowActions.Controls.Add(chkRealtime);
            rowActions.Controls.Add(btnGenerate);

            var rowTable = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            rowTable.Controls.Add(new Label { Text = "Таблица:", AutoSize = true, Margin = new Padding(3, 6, 3, 0) });
            rowTable.Controls.Add(cmbTable);
            rowTable.Controls.Add(btnRefresh);

            cmbTable.Items.AddRange(AirLoggerEfService.TableNames);
            cmbTable.SelectedItem = "UserException";

            Controls.Add(grid);
            Controls.Add(lblStatus);
            Controls.Add(rowTable);
            Controls.Add(rowActions);
            Controls.Add(rowConfig);

            btnOpenCfg.Click += (s, e) => OpenConfig();
            btnReloadCfg.Click += (s, e) => LoadConfig();
            btnConnect.Click += (s, e) => Connect();
            btnSeed.Click += (s, e) => Seed();
            chkRealtime.CheckedChanged += (s, e) => OnRealtimeChanged();
            btnGenerate.Click += (s, e) => GenerateException();
            btnRefresh.Click += (s, e) => ShowTable();
            cmbTable.SelectedIndexChanged += (s, e) => ShowTable();
        }

        private void SetStatus(bool ok, string text)
        {
            lblStatus.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
            lblStatus.Text = text;
        }

        private static string Root(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex.Message;
        }

        /// <summary>Вариант 12: чтение параметров подключения из JSON-файла.</summary>
        private void LoadConfig()
        {
            try
            {
                _cfg = DbConfig.Load(DbConfig.DefaultPath);
                txtConfig.Text = DbConfig.DefaultPath;
                SetStatus(true, "Конфигурация прочитана: " + _cfg.Describe());
            }
            catch (Exception ex)
            {
                _cfg = null;
                SetStatus(false, "Ошибка чтения appsettings.json: " + Root(ex));
                ExceptionLogger.LogException(ex);
            }
        }

        private void OpenConfig()
        {
            try
            {
                if (_cfg == null) LoadConfig();
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + DbConfig.DefaultPath + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                SetStatus(false, "Не удалось открыть файл: " + Root(ex));
                ExceptionLogger.LogException(ex);
            }
        }

        private void Connect()
        {
            try
            {
                LoadConfig();
                if (_cfg == null) return;
                Cursor = Cursors.WaitCursor;
                var svc = new AirLoggerEfService(_cfg.BuildConnectionString());
                svc.EnsureDatabase();
                _svc = svc;
                HookTabs();
                SetStatus(true, "Подключено (EF Code First): " + _cfg.Describe());
                ShowTable();
            }
            catch (Exception ex)
            {
                _svc = null;
                SetStatus(false, "Ошибка подключения: " + Root(ex));
                ExceptionLogger.LogException(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void HookTabs()
        {
            if (_tabs != null) return;
            _tabs = (Parent as TabPage)?.Parent as TabControl;
            if (_tabs == null) return;
            _formIndex = _tabs.SelectedIndex + 1;
            _tabs.SelectedIndexChanged += (s, e) => _formIndex = _tabs.SelectedIndex + 1;
        }

        private void ShowTable()
        {
            if (_svc == null || cmbTable.SelectedItem == null) return;
            try
            {
                grid.DataSource = _svc.Read(cmbTable.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                SetStatus(false, "Ошибка чтения таблицы: " + Root(ex));
                ExceptionLogger.LogException(ex);
            }
        }

        private void Seed()
        {
            if (_svc == null) Connect();
            if (_svc == null) return;
            try
            {
                bool added = _svc.Seed();
                SetStatus(true, added ? "Тестовые данные добавлены во все таблицы." : "Данные уже есть, повторно не добавлялись.");
                ShowTable();
            }
            catch (Exception ex)
            {
                SetStatus(false, "Ошибка добавления данных: " + Root(ex));
                ExceptionLogger.LogException(ex);
            }
        }

        /// <summary>Режим записи исключений в БД (сущность UserException) в реальном времени:
        /// включается и выключается пользователем.</summary>
        private void OnRealtimeChanged()
        {
            if (chkRealtime.Checked)
            {
                if (_svc == null) Connect();
                if (_svc == null)
                {
                    chkRealtime.Checked = false;
                    return;
                }
                if (_writer == null)
                {
                    _writer = ex => _svc?.LogException(ex, _formIndex);
                    ExceptionLogger.DbWriter += _writer;
                }
                SetStatus(true, "Режим записи исключений в БД: ВКЛЮЧЕН.");
            }
            else if (_writer != null)
            {
                ExceptionLogger.DbWriter -= _writer;
                _writer = null;
                SetStatus(true, "Режим записи исключений в БД: выключен (исключения пишутся только в файл и на форму).");
            }
        }

        private void GenerateException()
        {
            try
            {
                switch (_generated++ % 3)
                {
                    case 0:
                        var arr = new int[3];
                        int idx = int.Parse("5");
                        arr[idx] = 1;
                        break;
                    case 1:
                        int.Parse("abc");
                        break;
                    default:
                        int zero = int.Parse("0");
                        int r = 10 / zero;
                        break;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(ex);
            }
            if (_svc != null && cmbTable.SelectedItem != null && cmbTable.SelectedItem.ToString() == "UserException")
                ShowTable();
        }
    }
}
