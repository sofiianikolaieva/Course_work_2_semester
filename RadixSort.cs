using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortFile_1
{
    class RadixSort : SortBase
    {
        //Створюємо клас для порозрядного сортування
        //Дочірній клас наслідуючи від батьківського класу SortBase 
        public override void DoSort(WorkData.SortOrder? sortOrder)
        {
            Program.WorkProtocol.СomparisonsCount = 0;
            Program.WorkProtocol.TransferCount = 0;

            //int max;
            Program.form1.lableMessageBottom.Text = $"Відбувається визначення максимального значення";
            //Визначення мін і макс значень
            this.max = arr[0];
            for (int i = 0; i < arr.Count; i++)
            {
                Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння
                if (arr[i] > this.max)
                {
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                    max = arr[i];
                }

                CheckStopProcess(); //Перевірка припинення
                Visualization(0, i, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }
            FillCurArr(VisualizeType.current);
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

            // LSD Radix Sort
            this.curArr.Clear();
            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountingSortByDigit(arr, exp, sortOrder); // Процедура сортування по рорзряду
            }
            FillCurArr(VisualizeType.sorted);
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

        }

        private void CountingSortByDigit(List<int> arr, int exp, WorkData.SortOrder? sortOrder)
        {
            int n = arr.Count;
            int[] output = new int[n];
            int[] count = new int[10]; // цифри 0-9

            Program.form1.lableMessageBottom.Text = $"Відбувається підрахунок для розряду {exp}";
            // 1. Підрахунок
            for (int i = 0; i < n; i++)
            {
                int digit = (arr[i] / exp) % 10;
                count[digit]++;
                Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                CheckStopProcess(); //Перевірка припинення
                Visualization(0, i, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }
            FillCurArr(VisualizeType.current);
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

            this.curArr.Clear();
            Program.form1.lableMessageBottom.Text = $"Відбувається визначення префіксних сум для розряду {exp}";
            if (sortOrder == WorkData.SortOrder.desc)
            {
                // 2. Префіксні суми для DESC
                for (int i = 8; i >= 0; i--)
                {
                    count[i] += count[i + 1];
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                }
            }
            else
            {
                // 2. Префіксні суми для ASC
                for (int i = 1; i < 10; i++)
                {
                    count[i] += count[i - 1];
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                }
            }

            this.curArr.Clear();
            Program.form1.lableMessageBottom.Text = $"Відбувається побудова допоміжного масиву для розряду {exp}";
            // 3. Побудова output (ВАЖЛИВО: з кінця для стабільності)
            for (int i = n - 1; i >= 0; i--)
            {
                int digit = (arr[i] / exp) % 10;

                output[count[digit] - 1] = arr[i];
                count[digit]--;
                Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                CheckStopProcess(); //Перевірка припинення
                Visualization(i, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }
            FillCurArr(VisualizeType.current);
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

            this.curArr.Clear();
            Program.form1.lableMessageBottom.Text = $"Відбувається відновлення відсортованог масиву для розряду {exp}";
            // 4. Копіюємо назад
            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];

                Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                CheckStopProcess(); //Перевірка припинення
                Visualization(0, i, 10, (this.max / (exp * 10) > 0) ? VisualizeType.current : VisualizeType.sorted); //Візуалізація стовпчикової діаграми

            }
            FillCurArr((this.max / (exp * 10) > 0) ? VisualizeType.current : VisualizeType.sorted);
            Visualization(0, n, 10, (this.max / (exp * 10) > 0) ? VisualizeType.current : VisualizeType.sorted); //Візуалізація стовпчикової діаграми

        }
    }
}
