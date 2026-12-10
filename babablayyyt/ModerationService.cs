using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace babablayyyt
{
   public class ModerationService
    {
        public bool CheckProfile(studentmatching student)
        {
            
                if (string.IsNullOrWhiteSpace(student.Name))
                {
                    return false;
                }

                if (student.Age < 18)
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.Goal))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.Language))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.DesiredLanguage))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.Gender))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.DesiredGender))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(student.Interests))
                {
                    return false;
                }

                return true;
            }


        }
}
