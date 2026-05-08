using System.Diagnostics;

namespace Laba_2_OOP
{
    public partial class Form1 : Form
    {
        // Количество потоков (точнее задач TPL) для многопоточной обработки.
        // По заданию фиксируем равным 8.
        private const int ThreadCount = 8;

        // Тут храним загруженную картинку. Делаем поле, чтобы её было видно во всех методах формы.
        private Bitmap? _sourceImage;
        // И результат после фильтра - чтобы можно было его сохранить
        private Bitmap? _resultImage;

        // Запоминаем время однопоточной обработки, чтобы потом посчитать ускорение
        // при многопоточной обработке (сравнение ради этого и делаем).
        private long _lastSingleThreadMs = -1;

        public Form1()
        {
            InitializeComponent();
        }

        // Обработчик кнопки "Загрузить".
        // Открывает диалог выбора файла и грузит картинку в pictureBox.
        private void btnLoad_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // Освобождаем память от предыдущей картинки если была
                _sourceImage?.Dispose();
                _resultImage?.Dispose();
                _resultImage = null;
                pbResult.Image = null;

                // Грузим картинку через FromFile, но сразу копируем в свой Bitmap.
                // Это нужно потому что FromFile держит файл занятым, а нам это не надо.
                using (var temp = Image.FromFile(openFileDialog.FileName))
                {
                    _sourceImage = new Bitmap(temp);
                }

                pbOriginal.Image = _sourceImage;

                // После загрузки разблокируем кнопки обработки
                btnSingleThread.Enabled = true;
                btnMultiThread.Enabled = true;
                btnSave.Enabled = false;

                // Сбрасываем старые замеры
                lblSingleTime.Text = "Однопоточно: -";
                lblMultiTime.Text = "Многопоточно: -";
                lblSpeedup.Text = "Ускорение: -";
                _lastSingleThreadMs = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить картинку: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик кнопки "Сохранить" - просто кидает результат в файл.
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_resultImage == null) return;

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _resultImage.Save(saveFileDialog.FileName);
                MessageBox.Show("Сохранено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик кнопки "Однопоточно".
        // Запускает фильтр в одном потоке и замеряет время через Stopwatch.
        private void btnSingleThread_Click(object? sender, EventArgs e)
        {
            if (_sourceImage == null) return;

            // На время обработки выключаем кнопки и меняем курсор на песочные часы,
            // чтобы юзер понимал что программа работает а не висит
            SetUiBusy(true);

            try
            {
                // Stopwatch - точный таймер, его рекомендуют использовать для таких замеров
                var sw = Stopwatch.StartNew();
                var result = MedianFilter.ApplySingleThread(_sourceImage);
                sw.Stop();

                _lastSingleThreadMs = sw.ElapsedMilliseconds;
                lblSingleTime.Text = $"Однопоточно: {_lastSingleThreadMs} мс";

                ShowResult(result);
                UpdateSpeedupLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        // Обработчик кнопки "Многопоточно".
        // Запускает фильтр на 8 задачах (количество фиксировано константой ThreadCount).
        private void btnMultiThread_Click(object? sender, EventArgs e)
        {
            if (_sourceImage == null) return;

            SetUiBusy(true);

            try
            {
                var sw = Stopwatch.StartNew();
                var result = MedianFilter.ApplyParallel(_sourceImage, ThreadCount);
                sw.Stop();

                lblMultiTime.Text = $"Многопоточно ({ThreadCount} зад.): {sw.ElapsedMilliseconds} мс";

                ShowResult(result);
                UpdateSpeedupLabel(sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        // Показываем результат в правом PictureBox и сохраняем в поле,
        // чтобы потом можно было нажать "Сохранить".
        private void ShowResult(Bitmap result)
        {
            _resultImage?.Dispose();
            _resultImage = result;
            pbResult.Image = _resultImage;
            btnSave.Enabled = true;
        }

        // Обновляет лейбл с ускорением.
        // Считаем как время однопоточно / время многопоточно.
        // Если значение > 1 - значит многопоточный режим реально быстрее.
        private void UpdateSpeedupLabel(long? lastMultiMs = null)
        {
            // Если ещё не делали один из замеров - считать нечего
            if (_lastSingleThreadMs <= 0) return;

            long multiMs;
            if (lastMultiMs.HasValue)
            {
                multiMs = lastMultiMs.Value;
            }
            else
            {
                // Если многопоточно ещё не запускали - тоже выходим
                return;
            }

            if (multiMs <= 0) return;

            double speedup = (double)_lastSingleThreadMs / multiMs;
            lblSpeedup.Text = $"Ускорение: x{speedup:F2}";
        }

        // Маленький хелпер - блокируем/разблокируем UI на время работы.
        // Чтобы юзер не нажал что-то ещё пока картинка обрабатывается.
        private void SetUiBusy(bool busy)
        {
            btnLoad.Enabled = !busy;
            btnSave.Enabled = !busy && _resultImage != null;
            btnSingleThread.Enabled = !busy && _sourceImage != null;
            btnMultiThread.Enabled = !busy && _sourceImage != null;
            this.Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            // Принудительно перерисовываем форму, чтобы курсор и кнопки точно обновились
            Application.DoEvents();
        }
    }
}
