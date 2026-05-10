using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortFile_1
{
    //Створюємо клас для флеш сортування
    //Дочірній клас наслідуючи від батьківського класу SortBase
    class FlashSort : SortBase
    {

        public override void DoSort(WorkData.SortOrder? sortOrder)
        {
            Program.WorkProtocol.СomparisonsCount = 0;
            Program.WorkProtocol.TransferCount = 0;

            int n = arr.Count;
            int maxIndex = 0;

            // 1. Знаходимо min, max значення
            min = arr[0];
            max = arr[0];
            Program.form1.lableMessageBottom.Text = $"Відбувається визначення мінімального і максимального значень";//Візуалізація поточної операції
            for (int i = 1; i < n; i++)
            {
                Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння
                if (arr[i] < min)
                {
                    min = arr[i];
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                }
                else if (arr[i] > max)
                {
                    max = arr[i];
                    maxIndex = i;
                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                }
                CheckStopProcess(); //Перевірка припинення
                Visualization(0, i, 10, VisualizeType.current); //Візуалізація стовпчикової діаграми
            }

            if (min == max)
                return;

            // 2.Візначаємо кількість класів (~0.43 * n).  0.43 - емпірично підібране значення
            int m = (int)(0.43 * n);
            if (m < 2) m = 2;

            int[] l = new int[m];

            double c1 = (double)(m - 1) / (max - min);

            // 3. Визначаємо, в який клас попадає число
            Program.form1.lableMessageBottom.Text = $"Відбувається визначення, в який клас попадає число";//Візуалізація поточної операції
            for (int i = 0; i < n; i++)
            {
                int k = (sortOrder == WorkData.SortOrder.desc)
                    ? (int)(c1 * (max - arr[i]))
                    : (int)(c1 * (arr[i] - min));
                l[k]++;
            }

            // 4. Заповнюємо масив з межами класів
            for (int i = 1; i < m; i++)
            {
                l[i] += l[i - 1];
            }

            // 5. Міняємо max на перший елемент, для оптимізації циклу перестановок
            Swap(arr, maxIndex, 0);

            // 6. Розподілення елементів по потрібних класах 
            Program.form1.lableMessageBottom.Text = $"Відбувається розподілення елементів по потрібних класах";//Візуалізація поточної операції
            this.curArr.Clear();

            int move = 0;
            int j = 0;
            int k1 = m - 1;

            while (move < n - 1)
            {
                while (j > l[k1] - 1)
                {
                    j++;
                    k1 = (sortOrder == WorkData.SortOrder.desc)
                        ? (int)(c1 * (max - arr[j]))
                        : (int)(c1 * (arr[j] - min));
                }

                int flash = arr[j];

                while (j != l[k1])
                {
                    k1 = (sortOrder == WorkData.SortOrder.desc)
                        ? (int)(c1 * (max - flash))
                        : (int)(c1 * (flash - min));

                    int pos = l[k1] - 1;

                    Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                    int temp = arr[pos];
                    arr[pos] = flash;
                    flash = temp;

                    l[k1]--;
                    move++;

                    CheckStopProcess(); //Перевірка припинення
                    Visualization(0, move, 3, VisualizeType.current); //Візуалізація стовпчикової діаграми
                }
            }

            // 7. Фінальне сортування (Insertion Sort)
            Program.form1.lableMessageBottom.Text = $"Відбувається фінальнк сортування (Insertion Sort)";//Візуалізація поточної операції
            this.curArr.Clear();
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j2 = i - 1;

                if (sortOrder == WorkData.SortOrder.desc)
                {
                    Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння
                    while (j2 >= 0 && arr[j2] < key)
                    {
                        Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                        arr[j2 + 1] = arr[j2];
                        j2--;
                    }
                }
                else
                {
                    Program.WorkProtocol.СomparisonsCount++; //Рахуємо поріваняння
                    while (j2 >= 0 && arr[j2] > key)
                    {
                        Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                        arr[j2 + 1] = arr[j2];
                        j2--;
                    }
                }

                Program.WorkProtocol.TransferCount++; //Рахуємо перезаписи елементів
                arr[j2 + 1] = key;

                CheckStopProcess(); //Перевірка припинення
                Visualization(0, i, 10, VisualizeType.sorted); //Візуалізація стовпчикової діаграми

            }
            FillCurArr(VisualizeType.sorted);
        }

        private static void Swap(List<int> arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}
