using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace masterpol1
{
    public partial class Form1 : Form
    {
        private System.Collections.Generic.List<TabPage> _allTabPages;
        private Panel _topPanel;
        private PictureBox _logoBox;
        private Label _titleLabel;
        private Label _roleLabel;
        private Panel _bottomPanel;
        private Button _btnHistory;
        private Button _btnCalc;
        private Button _btnPartnerSales;
        private Button _btnExit;
        public Form1()
        {
            InitializeComponent();
        }

        private void FillAllTables()
        {
            this.типыПродукцииTableAdapter.ClearBeforeFill = true;
            this.типыМатериаловTableAdapter.ClearBeforeFill = true;
            this.сотрудникиTableAdapter.ClearBeforeFill = true;
            this.продукцияTableAdapter.ClearBeforeFill = true;
            this.продажиTableAdapter.ClearBeforeFill = true;
            this.поставщикиTableAdapter.ClearBeforeFill = true;
            this.поставкиTableAdapter.ClearBeforeFill = true;
            this.партнёрыTableAdapter.ClearBeforeFill = true;
            this.материалыTableAdapter.ClearBeforeFill = true;

            this.типыПродукцииTableAdapter.Fill(this.иванов_Данила_УПDataSet.ТипыПродукции);
            this.типыМатериаловTableAdapter.Fill(this.иванов_Данила_УПDataSet.ТипыМатериалов);
            this.сотрудникиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Сотрудники);
            this.продукцияTableAdapter.Fill(this.иванов_Данила_УПDataSet.Продукция);
            this.поставщикиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Поставщики);
            this.партнёрыTableAdapter.Fill(this.иванов_Данила_УПDataSet.Партнёры);
            this.материалыTableAdapter.Fill(this.иванов_Данила_УПDataSet.Материалы);
            this.поставкиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Поставки);
            this.продажиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Продажи);
        }

        // Вспомогательный метод для юнит-тестов — вычисляет сумму поставок
        public decimal CalculateTotalSupplyCost()
        {
            decimal total = 0m;
            foreach (var row in this.иванов_Данила_УПDataSet.Поставки)
            {
                if (!row.IsОбщаяСтоимостьNull())
                    total += row.ОбщаяСтоимость;
            }
            return total;
        }
        private void HideIdentityColumn(DataGridView grid, string dataPropertyName)
        {
            if (grid == null) return;
            var col = grid.Columns.Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.DataPropertyName == dataPropertyName);
            if (col != null) col.Visible = false;
        }

        private void HideAllIdentityColumns()
        {
            HideIdentityColumn(this.материалыDataGridView, "ИдентификаторМатериала");
            HideIdentityColumn(this.партнёрыDataGridView, "ИдентификаторПартнёра");
            HideIdentityColumn(this.поставкиDataGridView, "ИдентификаторПоставки");
            HideIdentityColumn(this.поставщикиDataGridView, "ИдентификаторПоставщика");
            HideIdentityColumn(this.продажиDataGridView, "ИдентификаторПродажи");
            HideIdentityColumn(this.продукцияDataGridView, "ИдентификаторПродукта");
            HideIdentityColumn(this.сотрудникиDataGridView, "ИдентификаторСотрудника");
            HideIdentityColumn(this.типыМатериаловDataGridView, "ИдентификаторТипаМатериала");
            HideIdentityColumn(this.типыПродукцииDataGridView, "ИдентификаторТипаПродукции");
        }

        private static IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }

        private void ApplyRolePermissions()
        {
            // Собираем все гриды и навигаторы на форме
            var allGrids = GetAllControls(this).OfType<DataGridView>().ToList();
            var allNavs = GetAllControls(this).OfType<BindingNavigator>().ToList();

            // По умолчанию — запрет редактирования
            foreach (var grid in allGrids)
            {
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
            }
            foreach (var nav in allNavs)
                nav.Enabled = false;

            // Функция включения редактирования для выбранного грида и связанного навигатора
            void EnableEdit(DataGridView grid)
            {
                if (grid == null) return;
                grid.ReadOnly = false;
                grid.AllowUserToAddRows = true;
                grid.AllowUserToDeleteRows = true;

                var bs = grid.DataSource as BindingSource;
                if (bs == null) return;
                foreach (var nav in allNavs)
                {
                    if (ReferenceEquals(nav.BindingSource, bs))
                        nav.Enabled = true;
                }
            }

            // Администратор: полный доступ
            if (UserSession.Role == UserRole.Администратор)
            {
                foreach (var grid in allGrids)
                {
                    grid.ReadOnly = false;
                    grid.AllowUserToAddRows = true;
                    grid.AllowUserToDeleteRows = true;
                }
                foreach (var nav in allNavs) nav.Enabled = true;
                return;
            }

            // Менеджер: редактировать Поставки и Продажи, остальное — просмотр
            if (UserSession.Role == UserRole.Менеджер)
            {
                EnableEdit(this.поставкиDataGridView);
                EnableEdit(this.продажиDataGridView);
                return;
            }

            // Поставщик: редактировать только Поставки
            if (UserSession.Role == UserRole.Поставщик)
            {
                EnableEdit(this.поставкиDataGridView);
                return;
            }

            // Партнёр: редактировать (создавать) Продажи, остальное — просмотр
            if (UserSession.Role == UserRole.Партнёр)
            {
                EnableEdit(this.продажиDataGridView);
                return;
            }
        }

        private TabPage GetTabPage(Control c)
        {
            while (c != null && !(c is TabPage)) c = c.Parent;
            return c as TabPage;
        }

        private void ApplyRoleVisibility()
        {
            if (_allTabPages == null)
            {
                _allTabPages = new System.Collections.Generic.List<TabPage>();
                foreach (TabPage tp in this.tabControl1.TabPages) _allTabPages.Add(tp);
            }

            this.tabControl1.TabPages.Clear();

            void Allow(params Control[] gridMarkers)
            {
                var allowed = new System.Collections.Generic.HashSet<TabPage>();
                foreach (var m in gridMarkers)
                {
                    var tp = GetTabPage(m);
                    if (tp != null) allowed.Add(tp);
                }
                foreach (var tp in _allTabPages)
                    if (allowed.Contains(tp)) this.tabControl1.TabPages.Add(tp);
            }

            // Показываем только нужные вкладки по ролям
            if (UserSession.Role == UserRole.Администратор)
            {
                foreach (var tp in _allTabPages) this.tabControl1.TabPages.Add(tp);
            }
            else if (UserSession.Role == UserRole.Менеджер)
            {
                Allow(this.поставкиDataGridView, this.продажиDataGridView);
            }
            else if (UserSession.Role == UserRole.Поставщик)
            {
                Allow(this.поставкиDataGridView);
            }
            else if (UserSession.Role == UserRole.Партнёр)
            {
                Allow(this.продажиDataGridView);
            }
        }

        private void UpdateActionButtonsVisibility()
        {
            if (_btnPartnerSales == null || _btnCalc == null) return;

            // "Продажи партнёра" показываем только там, где логически есть доступ к списку партнёров
            // Администратор и Менеджер — да; Поставщик и Партнёр — нет
            _btnPartnerSales.Visible = (UserSession.Role == UserRole.Администратор || UserSession.Role == UserRole.Менеджер);

            // Калькулятор доступен всем
            _btnCalc.Visible = true;
        }

        private void SetupUiChrome()
        {
            // Top header panel
            _topPanel = new Panel { Height = 80, Dock = DockStyle.Top, BackColor = System.Drawing.Color.White };
            _logoBox = new PictureBox { Left = 12, Top = 10, Width = 64, Height = 64, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.None };
            // If you have a logo in resources, assign it here: _logoBox.Image = Properties.Resources.YourLogo;
            _titleLabel = new Label { Left = 100, Top = 26, AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold), Text = string.Empty, Visible = false };
            _roleLabel = new Label { AutoSize = true, Top = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            _topPanel.Controls.Add(_logoBox);
            _topPanel.Controls.Add(_titleLabel);
            _topPanel.Controls.Add(_roleLabel);
            this.Controls.Add(_topPanel);

            // Position role label to the right
            _topPanel.Resize += (s, e) =>
            {
                _roleLabel.Left = _topPanel.Width - _roleLabel.Width - 16;
            };

            // Bottom actions panel (оставляем только нужные кнопки)
            _bottomPanel = new Panel { Height = 48, Dock = DockStyle.Bottom, BackColor = System.Drawing.ColorTranslator.FromHtml("#F4E8D3") };
            _btnHistory = new Button { Text = "Продажи партнёра", Width = 160, Left = 12, Top = 10 };
            _btnCalc = new Button { Text = "Калькулятор", Width = 120, Left = 12 + 170, Top = 10 };
            _btnPartnerSales = _btnHistory; // алиас для понятности кода
            _btnExit = new Button { Text = "Выход", Width = 100, Top = 10, Anchor = AnchorStyles.Right };
            _bottomPanel.Controls.AddRange(new Control[] { _btnPartnerSales, _btnCalc, _btnExit });
            this.Controls.Add(_bottomPanel);
            _bottomPanel.Resize += (s, e) =>
            {
                _btnExit.Left = _bottomPanel.Width - _btnExit.Width - 12;
            };

            // Wire minimal handlers
            var accent = System.Drawing.ColorTranslator.FromHtml("#67BA80");
            foreach (var b in new[] { _btnPartnerSales, _btnCalc })
            {
                b.BackColor = accent;
                b.ForeColor = System.Drawing.Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
            }

            _btnExit.Click += (s, e) => this.Close();
            _btnCalc.Click += (s, e) => RunCalculator();
            _btnPartnerSales.Click += (s, e) => ShowSelectedPartnerSales();

            // Apply base style guide: form font/background
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;

            // Optional: grid styling to look cleaner
            foreach (var grid in GetAllControls(this).OfType<DataGridView>())
            {
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Gainsboro;
                grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
                grid.BorderStyle = BorderStyle.None;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
            }
        }

        private void ApplyGlobalStyle()
        {
            var accent = System.Drawing.ColorTranslator.FromHtml("#67BA80");
            foreach (var btn in GetAllControls(this).OfType<Button>())
            {
                btn.BackColor = accent;
                btn.ForeColor = System.Drawing.Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void ShowSelectedPartnerSales()
        {
            // ищем выбранного партнёра
            if (this.партнёрыDataGridView == null || this.партнёрыDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите партнёра во вкладке Партнёры.", "Продажи партнёра", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = this.партнёрыDataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
            {
                MessageBox.Show("Не удалось определить выбранного партнёра.", "Продажи партнёра", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int partnerId = Convert.ToInt32(row.Row["ИдентификаторПартнёра"]);
            string partnerName = Convert.ToString(row.Row["НазваниеКомпании"]);

            // отфильтруем локально таблицу Продажи в DataSet
            var dv = new DataView(this.иванов_Данила_УПDataSet.Продажи);
            dv.RowFilter = $"[ИдентификаторПартнёра] = {partnerId}";

            // создаём простую форму-список
            var f = new Form
            {
                Text = $"Продажи: {partnerName}",
                StartPosition = FormStartPosition.CenterParent,
                Width = 800,
                Height = 500
            };
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dv,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            f.Controls.Add(grid);
            f.ShowDialog(this);
        }

        private void RunCalculator()
        {
            try
            {
                // Пример вычисления: суммарные затраты по поставкам (ОбщаяСтоимость из таблицы Поставки)
                decimal total = 0m;
                foreach (var d in this.иванов_Данила_УПDataSet.Поставки)
                {
                    if (!d.IsОбщаяСтоимостьNull())
                        total += d.ОбщаяСтоимость;
                }

                MessageBox.Show($"Сумма затрат по поставкам: {total:N2}", "Калькулятор", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Не удалось выполнить расчёт.", "Калькулятор", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Гарантируем валидные внешние ключи перед сохранением (минимальная защита от 0/NULL)
        private void EnsureForeignKeys()
        {
            int? defaultMaterialTypeId = GetFirstТипМатериалаId();
            int? defaultSupplierId = GetFirstПоставщикId();

            foreach (DataRow row in this.иванов_Данила_УПDataSet.Материалы.Rows)
            {
                if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
                {
                    object vType = row["ИдентификаторТипаМатериала"]; 
                    int currentType = (vType == DBNull.Value) ? 0 : Convert.ToInt32(vType);
                    if ((currentType <= 0) && defaultMaterialTypeId.HasValue)
                        row["ИдентификаторТипаМатериала"] = defaultMaterialTypeId.Value;

                    object vSupp = row["ИдентификаторПоставщика"]; 
                    int currentSupp = (vSupp == DBNull.Value) ? 0 : Convert.ToInt32(vSupp);
                    if ((currentSupp <= 0) && defaultSupplierId.HasValue)
                        row["ИдентификаторПоставщика"] = defaultSupplierId.Value;
                }
            }
        }

        private int? GetFirstТипМатериалаId()
        {
            if (this.иванов_Данила_УПDataSet.ТипыМатериалов.Rows.Count == 0) return null;
            return (int)this.иванов_Данила_УПDataSet.ТипыМатериалов.Rows[0]["ИдентификаторТипаМатериала"];
        }

        private int? GetFirstПоставщикId()
        {
            if (this.иванов_Данила_УПDataSet.Поставщики.Rows.Count == 0) return null;
            return (int)this.иванов_Данила_УПDataSet.Поставщики.Rows[0]["ИдентификаторПоставщика"];
        }

        private void материалыDataGridView_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            int? defaultType = GetFirstТипМатериалаId();
            int? defaultSupp = GetFirstПоставщикId();
            if (defaultType.HasValue)
                e.Row.Cells["dataGridViewTextBoxColumn2"].Value = defaultType.Value; // колонка типа материала
            if (defaultSupp.HasValue)
                e.Row.Cells["dataGridViewTextBoxColumn3"].Value = defaultSupp.Value; // колонка поставщика
        }

        private void материалыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            // Завершаем редактирование всех BindingSource, чтобы сохранить изменения из любого грida
            this.материалыBindingSource.EndEdit();
            this.партнёрыBindingSource.EndEdit();
            this.поставкиBindingSource.EndEdit();
            this.поставщикиBindingSource.EndEdit();
            this.продажиBindingSource.EndEdit();
            this.продукцияBindingSource.EndEdit();
            this.сотрудникиBindingSource.EndEdit();
            this.типыМатериаловBindingSource.EndEdit();
            this.типыПродукцииBindingSource.EndEdit();

            EnsureForeignKeys();
            this.tableAdapterManager.UpdateAll(this.иванов_Данила_УПDataSet);

            // Перезаполняем все таблицы, чтобы подтянуть реальные IDENTITY значения
            FillAllTables();
            HideAllIdentityColumns();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.ТипыПродукции". При необходимости она может быть перемещена или удалена.
            this.типыПродукцииTableAdapter.Fill(this.иванов_Данила_УПDataSet.ТипыПродукции);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.ТипыМатериалов". При необходимости она может быть перемещена или удалена.
            this.типыМатериаловTableAdapter.Fill(this.иванов_Данила_УПDataSet.ТипыМатериалов);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Продукция". При необходимости она может быть перемещена или удалена.
            this.продукцияTableAdapter.Fill(this.иванов_Данила_УПDataSet.Продукция);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Продажи". При необходимости она может быть перемещена или удалена.
            this.продажиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Продажи);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Поставщики);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this.иванов_Данила_УПDataSet.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Партнёры". При необходимости она может быть перемещена или удалена.
            this.партнёрыTableAdapter.Fill(this.иванов_Данила_УПDataSet.Партнёры);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "иванов_Данила_УПDataSet.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.иванов_Данила_УПDataSet.Материалы);
            // Скрываем первичные ключи (временные значения DataSet не показываем)
            HideAllIdentityColumns();

            // Отобразим текущего пользователя в заголовке формы
            if (UserSession.IsAuthenticated)
            {
                this.Text = $"Главная — {UserSession.Login} ({UserSession.Role})";
            }

            // Применим права доступа по ролям
            if (UserSession.IsAuthenticated)
            {
                ApplyRolePermissions();
                ApplyRoleVisibility();
                UpdateActionButtonsVisibility();
            }

            // Оформление верхней/нижней панели и заголовка
            SetupUiChrome();
            if (UserSession.IsAuthenticated)
            {
                _roleLabel.Text = $"{UserSession.Login} ({UserSession.Role})";
                _topPanel.PerformLayout();
                UpdateActionButtonsVisibility();
            }

            // Привязываем все кнопки "Сохранить данные" к общему обработчику сохранения
            this.материалыBindingNavigatorSaveItem.Click += материалыBindingNavigatorSaveItem_Click;
            this.toolStripButton7.Click += материалыBindingNavigatorSaveItem_Click;   // ТипыМатериалов
            this.toolStripButton14.Click += материалыBindingNavigatorSaveItem_Click;  // Сотрудники
            this.toolStripButton21.Click += материалыBindingNavigatorSaveItem_Click;  // Продукция
            this.toolStripButton28.Click += материалыBindingNavigatorSaveItem_Click;  // Продажи
            this.toolStripButton35.Click += материалыBindingNavigatorSaveItem_Click;  // Поставщики
            this.toolStripButton42.Click += материалыBindingNavigatorSaveItem_Click;  // Поставки
            this.toolStripButton49.Click += материалыBindingNavigatorSaveItem_Click;  // Партнёры
            this.toolStripButton56.Click += материалыBindingNavigatorSaveItem_Click;  // ТипыПродукции

            // Обеспечиваем порядок InsertUpdateDelete, чтобы родительские таблицы шли раньше дочерних
            this.tableAdapterManager.UpdateOrder = masterpol1.Иванов_Данила_УПDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;

            // Применим глобальный стиль на все кнопки
            ApplyGlobalStyle();
        }

        // Метод, на который ссылается Designer; делегирует в основной обработчик
        private void материалыBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            материалыBindingNavigatorSaveItem_Click(sender, e);
        }
    }
}
