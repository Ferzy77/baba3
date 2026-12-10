using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace babablayyyt
{
    class MatchingService
    {
        public int CalculateScore(studentmatching p1, studentmatching p2)
        {
            int result = 0;
            if (p1.Goal == p2.Goal)
            {
                result += 50;//подсче баллов

            }

            if (p1.Language == p2.DesiredLanguage && p2.Language == p1.DesiredLanguage)
            {
                result += 30;

            }
            foreach (string word in p1.InterestKeywords) //перебирает слова в анкете
            {
                if (p2.InterestKeywords.Contains(word)) //выделяет у 2 участника такое же ключевое слово
                {
                    result += 3;
                }
            }
            return result;
            // как повар который возвращает тебе результат чтоб ты мог его применить в отличие от того чтоб просто вывести на экран допустим через месседж бокс
        }

        // массив это как шкаф которые хранит несколько значений сразу а не толлько 1 инт
        public List<MatchResult> FindMatches(studentmatching currentUser, studentmatching[] students)
        {
            List<MatchResult> results = new List<MatchResult>();
            foreach (studentmatching candidate in students)
            {

                if (candidate.DesiredGender != "Неважно" &&
                    candidate.DesiredGender != currentUser.Gender)
                {
                    continue;
                }
                if (currentUser.Id == candidate.Id)
                {
                    continue;
                }
                if (candidate.IsApproved == false)
                {
                    continue;
                }
                if (currentUser.DesiredGender != candidate.Gender && currentUser.DesiredGender !="Неважно")
                {
                    continue;
                } 
                int score = CalculateScore(currentUser, candidate); //использовать старый алгоритм
                MatchResult match = new MatchResult();
                match.Student = candidate;
                match.Score = score;
                results.Add(match);
            }
            results = results.OrderByDescending(match => match.Score).ToList();//сортировка от самого большого. наоборот OrderBy

            return results;
        }

    }
}
