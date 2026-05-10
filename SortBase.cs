using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortFile_1
{
    public abstract class SortBase
    {
        public List<int> arr;
        public List<int> curArr;
        public List<int> sortedArr;
        public int barsCount; //Кількість стовпчиків
        public double stepWidth;//Кількість елементів у стовпчику 
        public int barIndexStart;
        public int barIndex;
        public int min;
        public int max;

        public enum VisualizeType { current, sorted }

        //Конструктор класса
        public SortBase()
        {
            this.arr = Program.WorkData.Arr;
            this.curArr = Program.WorkData.curArr;
            this.sortedArr = Program.WorkData.sortedArr;
            this.barsCount = Program.form1.barsCount; //Кількість стовпчиків
            this.stepWidth = (double)arr.Count / barsCount;//Кількість елементів у стовпчику 
            this.barIndexStart = 0;
        }
        public abstract void DoSort(WorkData.SortOrder? sortOrder);

        //Перервати виконання процесу сортування
        public void CheckStopProcess()
        {
            if (Program.WorkData.StopProcess)
            {
                Program.WorkData.StopProcess = false;
                throw new OperationCanceledException("StopProcess");

            }
        }

        //Візуалізація стовпчикової діаграми Поточна для поточного процесу мерджинга
        public void Visualization(int start1, int end1, int visualWidth, VisualizeType visualizeType)
        {
            if ((start1+end1) % ((int)stepWidth * visualWidth) == 0)
            {
                int barStart1 = (int)(start1 / stepWidth);
                int barEnd1 = (int)(end1 / stepWidth);
                for (int k = barStart1; k < barEnd1; k++)  // for (int k = barIndexStart; k <= barIndex; k++)
                {
                    if (visualizeType == VisualizeType.current)
                    {
                        if (!(curArr.Contains(k)))
                            curArr.Add(k);
                    }
                    if (visualizeType == VisualizeType.sorted)
                    {
                        if (!(sortedArr.Contains(k)))
                            sortedArr.Add(k);
                    }
                }
                Program.form1.DrawAllBarsExt(arr, curArr, sortedArr); //Промальовка для стовпчикової діаграми
                Application.DoEvents();                               //Щоб форма сприймала дії
            }
        }
        public void VisualizationDubl(int start1, int end1, int start2, int end2, int visualWidth, VisualizeType visualizeType)
        {
            if ((start1+end1+start2+end2) % ((int)stepWidth * visualWidth) == 0)
            {
                int barStart1 = (int)(start1 / stepWidth);
                int barEnd1 = (int)(end1 / stepWidth);
                for (int k = barStart1; k < barEnd1; k++) 
                {
                    if (visualizeType == VisualizeType.current)
                    {
                        if (!(curArr.Contains(k)))
                            curArr.Add(k);
                    }
                    if (visualizeType == VisualizeType.sorted)
                    {
                        if (!(sortedArr.Contains(k)))
                            sortedArr.Add(k);
                    }
                }
                int barStart2 = (int)(start2 / stepWidth);
                int barEnd2 = (int)(end2 / stepWidth);
                for (int k = barStart2; k < barEnd2; k++)  
                {
                    if (visualizeType == VisualizeType.current)
                    {
                        if (!(curArr.Contains(k)))
                            curArr.Add(k);
                    }
                    if (visualizeType == VisualizeType.sorted)
                    {
                        if (!(sortedArr.Contains(k)))
                            sortedArr.Add(k);
                    }
                }
                Program.form1.DrawAllBarsExt(arr, curArr, sortedArr); //Промальовка для стовпчикової діаграми
                Application.DoEvents();                               //Щоб форма сприймала дії
            }
        }


        //Заповнити допоміжний масив кольору стовпчиків
        public void FillCurArr(VisualizeType VisualizeType)
        {
            if (VisualizeType == VisualizeType.current)
            {
                this.curArr.Clear();
                for (int k = 0; k < barsCount; k++)
                {
                    if (!(curArr.Contains(k)))
                        curArr.Add(k);

                }
            }
            else if (VisualizeType == VisualizeType.sorted)
            {
                this.sortedArr.Clear();
                for (int k = 0; k < barsCount; k++)
                {
                    if (!(sortedArr.Contains(k)))
                        sortedArr.Add(k);

                }
            }
        }
    }
}
