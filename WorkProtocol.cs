using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortFile_1
{
    class WorkProtocol  //Кількісні характеристики процесу сортування 
    {
        public DateTime? DateStart { get; set; } //Дата початку сортування
        public DateTime? DateStop { get; set; }  //Дата закінчення сортування
        public WorkData.SortTp? SortTp { get; set; }       //Тип сортування
        public WorkData.SortOrder? SortOrder { get; set; } //Порядок сортування
        public int ArrCount { get; set; }         //Розмір масиву
        public int СomparisonsCount { get; set; } //Кількість порівнянь
        public int TransferCount { get; set; }    //Кількість перестановок
    }
}
