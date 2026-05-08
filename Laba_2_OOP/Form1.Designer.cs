namespace Laba_2_OOP
{
    partial class Form1
    {
        // Контейнер для компонентов формы
        private System.ComponentModel.IContainer components = null;

        // Кнопки
        private Button btnLoad;
        private Button btnSave;
        private Button btnSingleThread;
        private Button btnMultiThread;

        // Лейблы для отображения времени работы
        private Label lblSingleTime;
        private Label lblMultiTime;
        private Label lblSpeedup;

        // Подписи и сами PictureBox для исходного и обработанного изображения
        private Label lblOriginal;
        private Label lblResult;
        private PictureBox pbOriginal;
        private PictureBox pbResult;

        // Панели и контейнеры для разметки
        private Panel topPanel;
        private TableLayoutPanel mainLayout;

        // Диалоги для выбора файла
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        // Стандартный метод для очистки ресурсов
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Инициализация всех компонентов формы.
        // Делаем разметку из кода (без использования визуального дизайнера) -
        // так понятнее как всё устроено и проще читать в одном месте.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Кнопка "Загрузить"
            this.btnLoad = new Button();
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.Location = new Point(10, 10);
            this.btnLoad.Size = new Size(100, 30);
            this.btnLoad.Click += new EventHandler(this.btnLoad_Click);

            // Кнопка "Сохранить"
            this.btnSave = new Button();
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new Point(120, 10);
            this.btnSave.Size = new Size(100, 30);
            this.btnSave.Enabled = false; // пока не обработали - сохранять нечего
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            // Кнопка "Однопоточно"
            this.btnSingleThread = new Button();
            this.btnSingleThread.Text = "Однопоточно";
            this.btnSingleThread.Location = new Point(240, 10);
            this.btnSingleThread.Size = new Size(120, 30);
            this.btnSingleThread.Enabled = false;
            this.btnSingleThread.Click += new EventHandler(this.btnSingleThread_Click);

            // Кнопка "Многопоточно (8 потоков)" - количество потоков жёстко зафиксировано
            this.btnMultiThread = new Button();
            this.btnMultiThread.Text = "Многопоточно (8)";
            this.btnMultiThread.Location = new Point(370, 10);
            this.btnMultiThread.Size = new Size(140, 30);
            this.btnMultiThread.Enabled = false;
            this.btnMultiThread.Click += new EventHandler(this.btnMultiThread_Click);

            // Лейблы со временем выполнения и ускорением
            this.lblSingleTime = new Label();
            this.lblSingleTime.Text = "Однопоточно: -";
            this.lblSingleTime.Location = new Point(10, 50);
            this.lblSingleTime.Size = new Size(220, 20);

            this.lblMultiTime = new Label();
            this.lblMultiTime.Text = "Многопоточно: -";
            this.lblMultiTime.Location = new Point(240, 50);
            this.lblMultiTime.Size = new Size(220, 20);

            this.lblSpeedup = new Label();
            this.lblSpeedup.Text = "Ускорение: -";
            this.lblSpeedup.Location = new Point(470, 50);
            this.lblSpeedup.Size = new Size(220, 20);
            this.lblSpeedup.Font = new Font(this.lblSpeedup.Font, FontStyle.Bold);

            // Верхняя панель куда сложим все кнопки и инфо
            this.topPanel = new Panel();
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Height = 80;
            this.topPanel.Controls.Add(this.btnLoad);
            this.topPanel.Controls.Add(this.btnSave);
            this.topPanel.Controls.Add(this.btnSingleThread);
            this.topPanel.Controls.Add(this.btnMultiThread);
            this.topPanel.Controls.Add(this.lblSingleTime);
            this.topPanel.Controls.Add(this.lblMultiTime);
            this.topPanel.Controls.Add(this.lblSpeedup);

            // Подписи над PictureBox-ами
            this.lblOriginal = new Label();
            this.lblOriginal.Text = "Оригинал";
            this.lblOriginal.TextAlign = ContentAlignment.MiddleCenter;
            this.lblOriginal.Dock = DockStyle.Fill;
            this.lblOriginal.Font = new Font(this.lblOriginal.Font, FontStyle.Bold);

            this.lblResult = new Label();
            this.lblResult.Text = "Результат";
            this.lblResult.TextAlign = ContentAlignment.MiddleCenter;
            this.lblResult.Dock = DockStyle.Fill;
            this.lblResult.Font = new Font(this.lblResult.Font, FontStyle.Bold);

            // PictureBox для оригинала.
            // SizeMode = Zoom - картинка сама подгоняется под размер, но не искажается
            this.pbOriginal = new PictureBox();
            this.pbOriginal.Dock = DockStyle.Fill;
            this.pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            this.pbOriginal.BorderStyle = BorderStyle.FixedSingle;
            this.pbOriginal.BackColor = Color.WhiteSmoke;

            // PictureBox для результата
            this.pbResult = new PictureBox();
            this.pbResult.Dock = DockStyle.Fill;
            this.pbResult.SizeMode = PictureBoxSizeMode.Zoom;
            this.pbResult.BorderStyle = BorderStyle.FixedSingle;
            this.pbResult.BackColor = Color.WhiteSmoke;

            // Главный layout - таблица 2x2 (заголовки в верхней строке, картинки во второй).
            // Делает интерфейс нормально тянущимся при ресайзе формы.
            this.mainLayout = new TableLayoutPanel();
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.RowCount = 2;
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            this.mainLayout.Controls.Add(this.lblOriginal, 0, 0);
            this.mainLayout.Controls.Add(this.lblResult, 1, 0);
            this.mainLayout.Controls.Add(this.pbOriginal, 0, 1);
            this.mainLayout.Controls.Add(this.pbResult, 1, 1);

            // Диалоги выбора файлов
            this.openFileDialog = new OpenFileDialog();
            this.openFileDialog.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png|Все файлы|*.*";
            this.openFileDialog.Title = "Выберите изображение";

            this.saveFileDialog = new SaveFileDialog();
            this.saveFileDialog.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
            this.saveFileDialog.Title = "Сохранить результат";

            // Настройки самой формы
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 650);
            this.MinimumSize = new Size(800, 500);
            this.Text = "Лабораторная 2 - Медианный фильтр (вариант 9)";
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.topPanel);
        }
    }
}
