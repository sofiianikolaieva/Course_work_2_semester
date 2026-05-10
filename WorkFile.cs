using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace SortFile_1
{
    //Клас Робота з файлами 
    class WorkFile
    {
        //Поля класу 
        public string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "input");
        public string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        //public string protocolDir = Path.Combine(Directory.GetCurrentDirectory(), "protocol");
        public string logDir = Path.Combine(Directory.GetCurrentDirectory(), "log");

        public string inputFileName;// Повний шлях до вхідного файлу
        public string outputFileName;// Повний шлях до вихідного файлу
        //public string protocolFileName;// Повний шлях до файлу протоколу
        public string logFileName;// Повний шлях до файлу лога

        //Відкрити файл з масивом
        public void openInputFile()
        {
            if (!Directory.Exists(this.inputDir)) //Створити вхідну папку якщо її нмає
                Directory.CreateDirectory(this.inputDir);

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Виберіть файл";
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dialog.InitialDirectory = this.inputDir;
            dialog.RestoreDirectory = true;

            if (dialog.ShowDialog() == DialogResult.OK) // Коло вибрали файл
            {
                this.inputFileName = dialog.FileName;
                Program.WorkData.Arr = LoadArray(Program.WorkFile.inputFileName); // читаємо файл і проводимо лог контроль
                if (Program.WorkData.Arr == null) 
                {
                    MessageBox.Show(
                       "Помилка завантаження масиву з файлу. Перевірте коректність змісту файла",
                       "Помилка завантаження масиву з файлу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }
                Program.WorkData.curArr = new List<int>();
                Program.WorkData.sortedArr = new List<int>();
            }

        }

        public void reopenInputFile()
        {
            Program.WorkData.Arr = LoadArray(Program.WorkFile.inputFileName); // читаємо файл і проводимо лог контроль
            if (Program.WorkData.Arr == null)
            {
                MessageBox.Show(
                   "Помилка завантаження масиву з файлу. Перевірте коректність змісту файла",
                   "Помилка завантаження масиву з файлу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Program.WorkData.curArr = new List<int>();
            Program.WorkData.sortedArr = new List<int>();
        }

        // Універсальна программа для запису масиву у файл
        public void writeArrFile(string fullFileName, List<int> arr)
        {
            string directory = Path.GetDirectoryName(fullFileName);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllLines(fullFileName, arr.ConvertAll(x => x.ToString()));
        }
        
        //Записати вихідний файл з відсортованим масивом
        public void writeOutputFile()
        {
            this.outputFileName = Path.Combine(this.outputDir,
                Path.GetFileNameWithoutExtension(this.inputFileName) + "_sorted" + Path.GetExtension(this.inputFileName));

            writeArrFile(this.outputFileName, Program.WorkData.Arr);
            Program.form1.lableMessageBottom.Text = Program.form1.lableMessageBottom.Text+$"Сформовано вихідний файл {this.outputFileName}. ";

        }

        public void writeLogFile()
        {
            this.logFileName = Path.Combine(this.logDir,"sortLog.csv");

            if (!Directory.Exists(this.logDir))
                Directory.CreateDirectory(this.logDir);

            bool fileExists = File.Exists(this.logFileName);

            using (StreamWriter writer = new StreamWriter(this.logFileName, true, System.Text.Encoding.GetEncoding(1251))) //true - додавати у кінець файлу, false- перезаписати файл
            {
                if (!fileExists)
                {
                    writer.WriteLine("Дата початку;Дата закінчення;Ім'я файлу;Тип сортування;Порядок сортування;Розмір масиву;Кількість порівнянь;Кількість перестановок;Вхідний файл;Вихідний файл");   // Шапка
                }
                writer.WriteLine($"{Program.WorkProtocol.DateStart:dd.MM.yyyy HH:mm:ss};" +
                                 $"{Program.WorkProtocol.DateStop:dd.MM.yyyy HH:mm:ss};" +
                                 $"{Path.GetFileName(this.inputFileName)};" +
                                 $"{Program.WorkProtocol.SortTp};" + 
                                 $"{Program.WorkProtocol.SortOrder};"+
                                 $"{Convert.ToString(Program.WorkProtocol.ArrCount)};" +
                                 $"{Convert.ToString(Program.WorkProtocol.СomparisonsCount)};" +
                                 $"{Convert.ToString(Program.WorkProtocol.TransferCount)};" +
                                 $"{Path.GetFileName(this.inputFileName)};" +
                                 $"{Path.GetFileName(this.outputFileName)}"
                );
            }

        }
        public void GenerateFile(string arrCount, string arrItemLen, string arrSort)
        {
            Program.WorkData.Arr = new List<int>();
            Program.WorkData.curArr = new List<int>(); //Масив номерів стовпчиків, що зараз обробляються (для стовпчикової діаграми) 
            Program.WorkData.sortedArr = new List<int>(); //Масив номерів стовпчиків, вже відсортовані (для стовпчикоої діаграми) 
            this.GenerateArr(Program.WorkData.Arr, Convert.ToInt32(arrCount), Convert.ToInt32(arrItemLen), arrSort);

            string fullFileName = Path.Combine(this.inputDir, $"genArr_{arrCount}_{arrItemLen}_{arrSort}.txt");
            fullFileName = this.GetUniqueFileName(fullFileName);
            this.writeArrFile(fullFileName, Program.WorkData.Arr);
            this.inputFileName = fullFileName;
            Program.form1.inputFileName.Text = Path.GetFileName(fullFileName);

        }

        public void GenerateArr(List<int> arr, int arrCount, int arrItemLen, string arrSort)
        {
            arr.Clear();

            Random rnd = new Random();

            int min = (int)Math.Pow(10, arrItemLen - 1);
            int max = (int)Math.Pow(10, arrItemLen) - 1;

            for (int i = 0; i < arrCount; i++)
            {
                arr.Add(rnd.Next(min, max + 1));
            }

            if (arrSort == "asc")
            {
                arr.Sort();
            }
            else if (arrSort == "desc")
            {
                arr.Sort();
                arr.Reverse();
            }
        }
        //Отримання унікльного імені файлу шляхом додавання _1/2/3.. для файла, що генерується
        public string GetUniqueFileName(string fullPath)
        {
            if (!File.Exists(fullPath))
                return fullPath;

            string directory = Path.GetDirectoryName(fullPath);
            string name = Path.GetFileNameWithoutExtension(fullPath);
            string extension = Path.GetExtension(fullPath);

            int counter = 1;

            string newPath;

            do
            {
                string newName = $"{name}_{counter}{extension}";
                newPath = Path.Combine(directory, newName);
                counter++;
            }
            while (File.Exists(newPath));

            return newPath;
        }
        public List<int> LoadArray(string fileName)
        {
            List<int> arr = new List<int>();
            int lineNumber = 0;
            foreach (string line in File.ReadLines(fileName))
            {
                lineNumber++;
                string s = line.Trim();
                if (!int.TryParse(s, out int value))
                {
                    MessageBox.Show(
                        $"Помилка у рядку {lineNumber}: '{line}' не є числом.",
                        "Помилка читання файлу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                arr.Add(value);
            }
            if (arr.Count == 0)
            {
                MessageBox.Show(
                    $"У файлі {fileName} відсутні дані для завантаження",
                    "Помилка читання файлу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;

            }

            return arr;
        }
    }
}
