using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;


namespace SortFile_1
{
    //Статичний класс створення основних об'єктов програми і запуска виконання 
    static class Program
    {
        //Властивості класу
        public static WorkData WorkData { get; set; } = new WorkData();//Робота з даними
        public static WorkFile WorkFile { get; set; } = new WorkFile();//Робота з файлами 
        public static WorkProtocol WorkProtocol { get; set; } = new WorkProtocol();//Протокол

        public static Form1 form1; //Візуальна форма(Інтерфейс)

        // Процедура: точка запуска виконання програми
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            form1 = new Form1();
            Application.Run(form1);
        }

    }
}
