using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace SortFile_1
{
    public partial class Form1 : Form
    {
        //Поля класу
        Brush backBrush;
        public int barsCountDef = 100; //Кількість стовпчиков початкова
        public int barsCount; //Кількість стовпчиков розрахована

        //Процедура конструктор класа 
        public Form1()
        {
            InitializeComponent();
            backBrush = new SolidBrush(panel1.BackColor);
            lableMessageBottom.Text = null;
            panel1.Paint += panel1_Paint;
        }

        //Процедура керування властивостями елементів форми 
        private void updateControls()
        {
            inputFileName.Text = Path.GetFileName(Program.WorkFile.inputFileName);
            if (Program.WorkData.Arr != null)
            {
                buttonSortProcess.Enabled = Program.WorkData.Arr.Count > 0;
                buttonReopenInputFile.Visible = Program.WorkData.Arr.Count > 0;

                panel1.Visible = true;
                SetBarsCount();
                panel1.Invalidate(); //Промалювати стовпчикову діаграму
            }
            else
            {
                buttonSortProcess.Enabled = false;
                buttonReopenInputFile.Visible = false;
                panel1.Visible = false;
            }

            if (inputFileName.Text != null)
            {
                buttonOpenInputFile.Text = "Обрати інший файл";
            }
            else
            {
                buttonOpenInputFile.Text = "Обрати файл";
            }
        }

        //Процедура, яка спрацьовує по кнопці "Оберіть файл"
        private void buttonOpenInputFile_Click(object sender, EventArgs e)
        {
            Program.WorkFile.openInputFile();

            if (Program.WorkData.Arr != null)
            {
                lableMessageBottom.Text = $"З файлу прочитано масив розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів";
            }

            updateControls();
        }
        //Процедура, яка спрацьовує по кнопці "Перечитати файл"
        private void buttonReopenInputFile_Click(object sender, EventArgs e)
        {
            Program.WorkFile.reopenInputFile();

            if (Program.WorkData.Arr != null)
            {
                lableMessageBottom.Text = $"З файлу прочитано масив розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів";
            }

            updateControls();

        }
        //Процедура, яка виконується по кнопці "Провести упорядкування масиву"
        private void buttonSortProcess_Click(object sender, EventArgs e)
        {
            buttonSortProcess.Enabled = false;
            buttonGenFile.Enabled = false;
            buttonOpenInputFile.Enabled = false;
            buttonReopenInputFile.Enabled = false;
            buttonStopProcess.Visible = true;

            WorkData.SortTp? sortTp = (radioSortTpRadix.Checked) ? WorkData.SortTp.Radix :
                                     (radioSortTpCounting.Checked) ? WorkData.SortTp.Counting :
                                     (radioSortTpBlock.Checked) ? WorkData.SortTp.Block :
                                     (radioSortTpFlash.Checked) ? WorkData.SortTp.Flash :
                                     (WorkData.SortTp?)null;
            if (sortTp == null)
            {
                MessageBox.Show(
                    $"Упорядкування масиву не може бути проведено, оскільки не задано Тип сортування",
                    "Помилка упорядкування масиву", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WorkData.SortOrder? sortOrder = radioSortTpAsc.Checked ? WorkData.SortOrder.asc :
                                            radioSortTpDesc.Checked ? WorkData.SortOrder.desc :
                                            (WorkData.SortOrder?)null;
            if (sortOrder == null)
            {
                MessageBox.Show(
                    $"Упорядкування масиву не може бути проведено, оскільки не задано Порядок сортування",
                    "Помилка упорядкування масиву", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Program.WorkData.sortArr(sortTp, sortOrder);
                Program.WorkFile.writeOutputFile();
                Program.WorkFile.writeLogFile();
            }
            catch (OperationCanceledException)
            {
                Program.WorkData.Arr = Program.WorkFile.LoadArray(Program.WorkFile.inputFileName); // читаємо файл і проводимо лог контроль
                Program.WorkData.curArr = new List<int>();
                Program.WorkData.sortedArr = new List<int>();

                lableMessageBottom.Text = "Процес перервано. ";
                if (Program.WorkData.Arr != null)
                {
                    lableMessageBottom.Text = lableMessageBottom.Text + $"З файлу повторно прочитано масив розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів";
                }
            }


            buttonSortProcess.Enabled = true;
            buttonGenFile.Enabled = true;
            buttonOpenInputFile.Enabled = true;
            buttonReopenInputFile.Enabled = true;
            buttonStopProcess.Visible = false;

            updateControls();
        }

        //Процедура, яка виконується по кнопці "Генерувати файл з масивом"
        private void buttonGenFile_Click(object sender, EventArgs e)
        {

            if (genFileElemCount.Text == "")
            {
                MessageBox.Show(
                    $"Генерування файлу з масивом не може бути проведено, оскільки не задано Розмір масиву",
                    "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                if (!int.TryParse(genFileElemCount.Text, out int result))
                {
                    MessageBox.Show(
                        $"Генерування файлу з масивом не може бути проведено, оскільки в параметрі Розмір масиву має бути вказано число в діапазоні від 100 до 50000",
                        "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    if (result < 100 || result > 50000)
                    {
                        MessageBox.Show(
                            $"Генерування файлу з масивом не може бути проведено, оскільки в параметрі Розмір масиву має бути вказано число в діапазоні від 100 до 50000",
                            "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            if (genFileElemLen.Text == "")
            {
                MessageBox.Show(
                    $"Генерування файлу з масивом не може бути проведено, оскільки не задано Розмір масиву",
                    "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                if (!int.TryParse(genFileElemLen.Text, out int genFileElemLenInt))
                {
                    MessageBox.Show(
                        $"Упорядкування масиву не може бути проведено, оскільки в параметрі Розмір масиву має бути вказано число в діапазоні від 0 до 6",
                        "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    if (genFileElemLenInt < 1 || genFileElemLenInt > 6)
                    {
                        MessageBox.Show(
                            $"Генерування файлу з масивом не може бути проведено, оскільки в параметрі Розмір масиву має бути вказано число в діапазоні від 0 до 6",
                            "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

            }



            string arrSort = (radioGenTpAsc.Checked) ? "asc" :
                             (radioGenTpDesc.Checked) ? "desc" :
                             (radioGenTpRand.Checked) ? "rand" :
                             "";

            if (arrSort == null)
            {
                MessageBox.Show(
                    $"Генерування файлу з масивом не може бути проведено, оскільки не задано Спосіб генерації",
                    "Помилка генерування файлу з масивом", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Program.WorkFile.GenerateFile(arrCount: genFileElemCount.Text, arrItemLen: genFileElemLen.Text, arrSort: arrSort);

            if (Program.WorkData.Arr != null)
            {
                lableMessageBottom.Text = $"Згенеровано файл з масивом розміром {Convert.ToString(Program.WorkData.Arr.Count)} елементів. Масив завантажений";
            }
            genFileElemCount.Text = null;
            genFileElemLen.Text = null;

            updateControls();
        }

        //Процедура обгортка для запуску із інших об'єктів для промальовки стовпчикої діаграми 
        public void DrawAllBarsExt(List<int> arr, List<int> cur, List<int> sorted)
        {
            try
            {
                using (Graphics g = panel1.CreateGraphics())
                {
                    DrawAllBars(g, arr, cur, sorted);
                }
            }
            catch
            {

            }
        }

        //Процедура обгортка для запуску при перевідкритті форми panel1.Invalidate(); для промальовки стовпчикої діаграми 
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            DrawAllBars(e.Graphics, Program.WorkData.Arr, Program.WorkData.curArr, Program.WorkData.sortedArr);
        }

        //Процедурв визначення кількості столбціа Стовпчикової діаграми з урахуванням некратність розміру масиву і кількість стовпчиків
        private void SetBarsCount()
        {
            barsCount = barsCountDef;
            int step = Math.Max(1, Program.WorkData.Arr.Count / barsCount);    //Кількість елементіів масиву в одному стовпчику
            int barsDop = (Program.WorkData.Arr.Count / step) - barsCount;     //Кількість доп елементів через некратность розміру масиву і кількості стовпчиків
            barsCount = barsCount + barsDop;

        }

        //Процедура промальовки стовпчикої діаграми 
        //Загальний масив, Масив номерів стовпчиків що відпрацьовуються зараз , Масив номерів стовпчиків, що відсортовані
        public void DrawAllBars(Graphics g, List<int> arr, List<int> cur, List<int> sorted)
        {
            if (panel1.IsDisposed || !panel1.IsHandleCreated)
                return;

            int step = Math.Max(1, arr.Count / barsCount);    //Кількість елементів масиву в одному стовпчику
 
            int maxValue = arr.Max();                         
            double scale = (double)panel1.Height / maxValue;  //Коєфіцієнт масштабування висоти стовпчика в залежності від значення елементу масиву

            //using (Graphics g = panel1.CreateGraphics())      //Створення графічного об'єкту
            {
                for (int b = 0; b < barsCount; b++)           //Перебор стовпчиків
                {
                    int start = b * step;                        //Стартовий елемент масиву для стовпчику
                    int end = Math.Min(start + step, arr.Count); //Фінішний елемент масиву для стовпчику

                    if (start >= arr.Count)        
                        break;

                    int sum = 0;
                    int count = 0;

                    for (int i = start; i < end; i++)
                    {
                        sum += arr[i];
                        count++;
                    }

                    int value = sum / count;  //Середне значення елемента масиву для стовпчику: сума значень елементів дітити на кількість елементів

                    int barHeight = (int)(value * scale);    //Приведена висота стовпчика у залежності від среднього значення елемента масиву для стовпчику
                    int y = panel1.Height - barHeight;       //Координата y лівого верхнього кута стовпчика
                    int left = b * panel1.Width / barsCount; //Координата х лівого верхнього кута стовпчика
                    int right = (b + 1) * panel1.Width / barsCount; //Координата х правого верхнього кута пстовпчика
                    int barWidth = right - left;                    //Ширина стовпчика

                    Brush brush = Brushes.White;        //Колір стовпчика 

                    if (cur != null && cur.Contains(b)) //Кольор для поточних стовпчиків
                        brush = Brushes.Yellow;

                    if (sorted != null && sorted.Contains(b)) //Коліор для відсортованих стовпчиков
                        brush = Brushes.Lime;

                    // очистити колонку
                    g.FillRectangle(
                        backBrush,      //Стиль, колір стовпчика
                        left,           //Координата х лівого верхнього кута прямокутника
                        0,              //Координата y лівого верхнього кута стовпчика
                        barWidth,       //Ширина стовпчика
                        panel1.Height); //Висота панелі

                    // стовпчик
                    g.FillRectangle(
                        brush,
                        left,
                        y,
                        barWidth - 1,
                        barHeight);

                    // рамка
                    g.DrawRectangle(
                        Pens.Black,
                        left,
                        y,
                        barWidth - 1,
                        barHeight);
                }
            }
        }

        private void buttonStopProcess_Click(object sender, EventArgs e)
        {
            Program.WorkData.StopProcess = true;
        }

    }
}
