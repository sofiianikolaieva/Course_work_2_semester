using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortFile_1
{
    //Створюємо клас для сортування підрахунком
    //Дочірній клас наслідуючи від батьківського класу SortBase 
    class CountingSort : SortBase
    {
        public override void DoSort(WorkData.SortOrder? sortOrder)
        {
            Program.WorkProtocol.СomparisonsCount = 0;
            Program.WorkProtocol.TransferCount = 0;

            Program.form1.lableMessageBottom.Text = $"Відбувається визначення мінімального і максимального значень";
            //Визначення мін і макс значень
            this.min = arr[0];
            this.max = arr[0];
            for (int i = 0; i < arr.Count; i++)
            {
                CheckStopProcess(); //Перевірка припинення

                Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння
                if (arr[i] < min)
                {
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                    min = arr[i];

                }
                else if (arr[i] > max)
                {
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                    max = arr[i];
                }

                Visualization(0, i, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

            int range = max - min + 1;

            int[] count = new int[range];

            this.curArr.Clear();
            Program.form1.lableMessageBottom.Text = $"Відбувається підрахунок елементів";
            // Підрахунок елементів
            for (int i = 0; i < arr.Count; i++)
            {
                CheckStopProcess(); //Перевірка припинення

                Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                count[arr[i] - min]++;

                Visualization(0, i, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }
            Visualization(0, arr.Count, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми

            //Відновлення відсортованого масиву
            Program.form1.lableMessageBottom.Text = $"Відбувається відновлення відсортованог масиву";
            this.curArr.Clear();
            int index = 0;
            if (sortOrder == WorkData.SortOrder.desc)
            {
                for (int i = range - 1; i >= 0; i--)
                {
                    while (count[i] > 0)
                    {
                        arr[index++] = i + min;
                        count[i]--;
                        Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                        CheckStopProcess(); //Перевірка припинення
                        Visualization(0, index, 10, VisualizeType.sorted); //Візуалізація стовпчикової діаграми
                    }
                }
            }
            else
            {
                for (int i = 0; i < range; i++)
                {
                    while (count[i] > 0)
                    {
                        arr[index++] = i + min;
                        count[i]--;
                        Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                        CheckStopProcess(); //Перевірка припинення
                        Visualization(0, index, 10, VisualizeType.sorted); //Візуалізація стовпчикової діаграми
                    }
                }
            }
            FillCurArr(VisualizeType.sorted);
        }
    }
}
