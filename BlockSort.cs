using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortFile_1
{
    class BlockSort : SortBase
    {
        //Створюємо клас для блочного сортування
        //Дочірній клас наслідуючи від батьківського класу SortBase 
            public override void DoSort(WorkData.SortOrder? sortOrder)
            {
            Program.WorkProtocol.СomparisonsCount = 0;
            Program.WorkProtocol.TransferCount = 0;

            // Вирахувати кількість блоків 
            int blockSize = 0; //= (int)Math.Sqrt(Arr.Count);
            do
            {
                blockSize = blockSize + (int)stepWidth;
            }
            while (blockSize < (int)Math.Sqrt(arr.Count)); //Оптимальна кільксть блоків корінь квадратний з довжини масиву
                                                           //Для коректної візуалізації вираховуємо через кратну кількість елементів масиву в одному стовпчику
            int blocksCount = (int)Math.Ceiling((double)arr.Count / blockSize);

            Program.form1.lableMessageBottom.Text = $"Відбувається поблочне сортування";
            //поблочне сортування
            for (int b = 0; b < blocksCount; b++)
            {
                int start = b * blockSize;
                int end = Math.Min(start + blockSize, arr.Count);

                ImpBubbleSortBlock(arr, start, end, sortOrder); //Сортування блока покращена бульбашка

            }
            Program.form1.lableMessageBottom.Text = $"Відбувається попарний послідовний мерджинг відсортованих блоків";
            FullMergeBlocks(blockSize, sortOrder); //Попарний послідовний мерджинг всіх блоків

            FillCurArr(VisualizeType.sorted);
        }
        //Сортування блока покращена бульбашка
        void ImpBubbleSortBlock(List<int> arr, int start, int end, WorkData.SortOrder? sortOrder)
        {
            int n = end;
            int lastSwap;

            while (n > start + 1)
            {
                lastSwap = start;

                for (int j = start; j < n - 1; j++)
                {
                    //Перервати виконання процесу сортування
                    if (Program.WorkData.StopProcess)
                    {
                        Program.WorkData.StopProcess = false;
                        throw new OperationCanceledException("StopProcess");
                    }

                    Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння

                    if (((arr[j] > arr[j + 1]) && sortOrder == WorkData.SortOrder.asc) ||
                        ((arr[j] < arr[j + 1]) && sortOrder == WorkData.SortOrder.desc))
                    {
                        Program.WorkProtocol.TransferCount++; //Рахуємо перестановки

                        int t = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = t;

                        lastSwap = j + 1;
                    }
                }

                CheckStopProcess(); //Перевірка припинення
                Visualization(lastSwap, end, 2, VisualizeType.current); //Візуалізація стовпчикової діаграми

                n = lastSwap;

                if (n == start)
                    break;
            }
            CheckStopProcess(); //Перевірка припинення
            Visualization(start, end, 2, VisualizeType.current); //Візуалізація стовпчикової діаграми
        }

        //Попарний послідовний мерджинг всіх блоков
        void FullMergeBlocks(int blockSize, WorkData.SortOrder? sortOrder)
        {
            var curArr = Program.WorkData.curArr;
            int n = arr.Count;

            while (blockSize < n)
            {
                curArr.Clear();
                for (int start = 0; start < n; start += 2 * blockSize)
                {
                    int mid = Math.Min(start + blockSize, n);
                    int end = Math.Min(start + 2 * blockSize, n);

                    if (mid < end)
                        Merge(start, mid, mid, end, sortOrder);
                }


                blockSize *= 2;
            }

        }
        //Мерджинг двох блоків
        void Merge(int start1, int end1, int start2, int end2, WorkData.SortOrder? sortOrder)
        {
            List<int> temp = new List<int>();
            int i = start1;
            int j = start2;

            while (i < end1 && j < end2)
            {
                Program.WorkProtocol.СomparisonsCount++; //Рахуємо порівняння
                Program.WorkProtocol.TransferCount++; //Рахуємо перестановки . При мерджингу кожне порівняння -  перестановка?
                if (((arr[i] <= arr[j]) && sortOrder == WorkData.SortOrder.asc) ||
                    ((arr[i] >= arr[j]) && sortOrder == WorkData.SortOrder.desc))
                {
                    temp.Add(arr[i]);
                    i++;
                }
                else
                {
                    temp.Add(arr[j]);
                    j++;
                }

                CheckStopProcess(); //Перевірка припинення
                VisualizationDubl(start1, i, start2, j, 5, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }

            while (i < end1)
                temp.Add(arr[i++]);

            while (j < end2)
                temp.Add(arr[j++]);

            for (int k = 0; k < temp.Count; k++)
            {
                arr[start1 + k] = temp[k];
            }
            CheckStopProcess(); //Перевірка припинення
            VisualizationDubl(start1, end1, start2, end2, 1, VisualizeType.current); //Візуалізація стовпчикової діаграми
        }
    }
}
