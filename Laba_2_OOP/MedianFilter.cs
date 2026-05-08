using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Laba_2_OOP
{
    // Класс с реализацией медианного фильтра (вариант 9 лабы).
    // Сама идея фильтра простая: для каждого пикселя берём окно 3х3 (он сам и 8 соседей),
    // сортируем эти 9 значений и берём средний (медиану). И так отдельно для R, G и B.
    // Фильтр хорошо убирает шум типа "соль и перец" и при этом не сильно мылит границы.
    public static class MedianFilter
    {
        // Однопоточный вариант. Просто перебираем все строки по очереди в одном потоке.
        public static Bitmap ApplySingleThread(Bitmap source)
        {
            // Получаем байты картинки и создаём пустой буфер для результата
            var (srcBytes, dstBytes, width, height, stride) = LockAndCopy(source, out Bitmap result, out BitmapData dstData);

            // Прогоняем фильтр по всем строкам в одном потоке
            ProcessRows(srcBytes, dstBytes, width, height, stride, 0, height);

            // Записываем обработанные байты обратно в Bitmap-результат и возвращаем
            UnlockAndWrite(result, dstData, dstBytes);
            return result;
        }

        // Многопоточный вариант через TPL.
        // Делим картинку на горизонтальные полосы по числу задач и параллельно обрабатываем.
        // По сути почти то же самое, что в методичке делалось со сложением матриц.
        public static Bitmap ApplyParallel(Bitmap source, int numberOfTasks)
        {
            if (numberOfTasks < 1) numberOfTasks = 1;

            var (srcBytes, dstBytes, width, height, stride) = LockAndCopy(source, out Bitmap result, out BitmapData dstData);

            // Считаем сколько строк достанется каждой задаче.
            // Если делится не нацело - остаток раскидываем по первым задачам, чтобы никто не простаивал.
            int rowsPerTask = height / numberOfTasks;
            int remainingRows = height % numberOfTasks;

            var tasks = new List<Task>(numberOfTasks);
            int currentRow = 0;

            for (int i = 0; i < numberOfTasks; i++)
            {
                int taskRows = rowsPerTask + (i < remainingRows ? 1 : 0);
                if (taskRows == 0) continue;

                // ВАЖНО: запоминаем границы в локальные переменные, иначе все задачи
                // захватят один и тот же currentRow (классическая ловушка с замыканиями)
                int startRow = currentRow;
                int endRow = startRow + taskRows;

                // Запускаем задачу через Task.Run - она сама пойдёт в пул потоков
                tasks.Add(Task.Run(() => ProcessRows(srcBytes, dstBytes, width, height, stride, startRow, endRow)));

                currentRow = endRow;
            }

            // Ждём пока все задачи доделают свою часть
            Task.WaitAll(tasks.ToArray());

            UnlockAndWrite(result, dstData, dstBytes);
            return result;
        }

        // Главный метод - обрабатывает диапазон строк [startRow; endRow).
        // Один и тот же метод используется и в одно- и в многопоточном вариантах,
        // чтобы не плодить дубль кода.
        private static void ProcessRows(byte[] src, byte[] dst, int width, int height, int stride,
            int startRow, int endRow)
        {
            // 24bpp = 3 байта на пиксель в порядке B, G, R (так в .NET принято)
            const int bpp = 3;

            // Буферы под 9 значений из окрестности 3х3.
            // Делаем их локальными для каждого вызова - тогда задачи не дерутся за один массив.
            byte[] rValues = new byte[9];
            byte[] gValues = new byte[9];
            byte[] bValues = new byte[9];

            for (int y = startRow; y < endRow; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int dstIndex = y * stride + x * bpp;

                    // Граничные пиксели не трогаем - у них нет полной окрестности 3х3.
                    // Самый простой вариант - просто скопировать их как есть.
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                    {
                        dst[dstIndex] = src[dstIndex];
                        dst[dstIndex + 1] = src[dstIndex + 1];
                        dst[dstIndex + 2] = src[dstIndex + 2];
                        continue;
                    }

                    // Собираем 9 соседей в три массива (по одному на канал)
                    int k = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int idx = (y + dy) * stride + (x + dx) * bpp;
                            bValues[k] = src[idx];
                            gValues[k] = src[idx + 1];
                            rValues[k] = src[idx + 2];
                            k++;
                        }
                    }

                    // Сортируем и берём 5-й элемент (индекс 4) - это медиана из 9 чисел
                    Array.Sort(bValues);
                    Array.Sort(gValues);
                    Array.Sort(rValues);

                    dst[dstIndex] = bValues[4];
                    dst[dstIndex + 1] = gValues[4];
                    dst[dstIndex + 2] = rValues[4];
                }
            }
        }

        // Вспомогательный метод: блокирует биты исходной картинки, копирует их в массив байтов,
        // создаёт пустую картинку-результат и блокирует её биты для записи.
        // Если работать через GetPixel/SetPixel - всё будет тормозить безбожно,
        // поэтому используем LockBits и работаем с массивом байт напрямую.
        private static (byte[] srcBytes, byte[] dstBytes, int width, int height, int stride)
            LockAndCopy(Bitmap source, out Bitmap result, out BitmapData dstData)
        {
            int width = source.Width;
            int height = source.Height;

            // Создаём пустой Bitmap для результата того же размера и формата 24bpp
            result = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            var rect = new Rectangle(0, 0, width, height);

            // Лочим биты исходника на чтение
            BitmapData srcData = source.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            // И биты результата на запись
            dstData = result.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;          // длина одной строки в байтах (с учётом выравнивания)
            int byteCount = stride * height;

            // Копируем байты из неуправляемой памяти в обычные массивы
            byte[] srcBytes = new byte[byteCount];
            byte[] dstBytes = new byte[byteCount];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, byteCount);

            // Биты исходника уже не нужны - сразу разблокируем
            source.UnlockBits(srcData);

            return (srcBytes, dstBytes, width, height, stride);
        }

        // Вспомогательный метод: записывает обработанные байты обратно в Bitmap-результат
        // и снимает блокировку битов.
        private static void UnlockAndWrite(Bitmap result, BitmapData dstData, byte[] dstBytes)
        {
            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            result.UnlockBits(dstData);
        }
    }
}
