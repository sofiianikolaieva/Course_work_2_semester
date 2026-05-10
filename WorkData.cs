using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace SortFile_1
{
    // Клас Робота з даними
    public class WorkData
    {
        public List<int> Arr { get; set; }    //Масив даних
        public List<int> curArr = new List<int>(); //Масив номерів стовпчиків, що зараз обробляються (для стовпчикової діаграми) 
        public List<int> sortedArr = new List<int>(); //Масив номерів стовпчиків, вже відсортовані (для стовпчикоої діаграми) 
        public bool StopProcess { get; set; } = false;
        public enum SortOrder { asc, desc }
        public enum SortTp { Radix, Counting, Block, Flash, Buble }

        //Сортування масиву
        public void sortArr(SortTp? sortTp, SortOrder? sortOrder)
        {
            Program.WorkProtocol.DateStart = DateTime.Now;
            Program.WorkProtocol.ArrCount = this.Arr.Count;
            Program.WorkProtocol.SortTp = sortTp;
            Program.WorkProtocol.SortOrder = sortOrder;

            curArr = new List<int>();
            sortedArr = new List<int>();

            Program.form1.lableMessageBottom.Text = $"виконується сортування масиву розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів. ";
            if (sortTp == SortTp.Block)
            {
                BlockSort blockSort = new BlockSort();
                blockSort.DoSort(sortOrder);
            }
            else if (sortTp == SortTp.Counting)
            {
                CountingSort countingSort = new CountingSort();
                countingSort.DoSort(sortOrder);
            }
            else if (sortTp == SortTp.Radix)
            {
                RadixSort radixSort = new RadixSort();
                radixSort.DoSort(sortOrder);
            }
            else if (sortTp == SortTp.Flash)
            {
                FlashSort flashSort = new FlashSort();
                flashSort.DoSort(sortOrder);
            }
            Program.form1.DrawAllBarsExt(Arr, curArr, sortedArr); //Промальовка для стовпчикоої діаграми
            Program.form1.lableMessageBottom.Text = $"Процесс сортування масиву розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів закінчений. " +
                                                    $"Кількість порівнянь {Program.WorkProtocol.СomparisonsCount}. " +
                                                    $"Кількість перезаписів {Program.WorkProtocol.TransferCount}. ";


            Program.WorkProtocol.DateStop = DateTime.Now;
        }

    }

}
