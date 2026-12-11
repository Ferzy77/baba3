using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace babablayyyt
{
    class StudentStorage
    {
        
        public List<studentmatching> LoadStudents()
        {
            List<studentmatching> students = new List<studentmatching>();

            string desktop = Environment.GetFolderPath(
    Environment.SpecialFolder.DesktopDirectory);

            string[] folders = { "dryg", "ayz", "kyltyra" };
            foreach (string folderName in folders)
            {
                string folder = Path.Combine(desktop, folderName);

                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(folder, "*.txt"))
                {
                    string[] lines = File.ReadAllLines(file);
                    if (lines.Length < 10)
                    {
                        continue;
                    }
                    studentmatching student = new studentmatching();
                    student.Name = lines[0];//- 1 линия имя
                    student.Age = Convert.ToInt32(lines[2]);
                    student.Interests = lines[3];
                    student.Goal = lines[4];
                    student.Language = lines[5];
                    student.DesiredLanguage = lines[6];
                    student.Gender = lines[7];
                    student.DesiredGender = lines[8];
                    student.Id = Convert.ToInt32(lines[9]);
                    student.InterestKeywords = student.Interests.Split(',');
                    for (int i = 0; i < student.InterestKeywords.Length; i++)
                    {
                        student.InterestKeywords[i] = student.InterestKeywords[i].Trim().ToLower();
                    }
                    ModerationService moderation = new ModerationService();
                    student.IsApproved = moderation.CheckProfile(student);
                    students.Add(student);
                }
                }
                return students;
            
          
        }
    }
}
