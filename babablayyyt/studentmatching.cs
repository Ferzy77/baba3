using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace babablayyyt
{
   public class studentmatching
        // поля для хранения даннных
    {
        
        public int Id;
        public bool IsApproved;
        public string Name;
        public int Age;
        public string Gender;
        public string Goal;
        public string Language;
        public string Interests;
        public string[] InterestKeywords; // массив для ключевых слов
        public string DesiredLanguage; //выбор человека по желаемому языку
        public string DesiredGender; // выбор человека по желаемоиу гендеру

    }
}
