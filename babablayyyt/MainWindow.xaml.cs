using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace babablayyyt
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            studentmatching p1 = new studentmatching();

            p1.Id = 1;
            p1.Name = "Иван";
            p1.Age = 18;
            p1.Gender = "Мужской";
            p1.Goal = "Дружба";
            p1.Language = "Русский";
            p1.DesiredLanguage = "Английский";
            p1.Interests = "Футбол,Бизнес, Кино";
            p1.InterestKeywords = new string[] { "Футбол", "Бизнес", "Кино", "Спорт" };//ключевые слова
            p1.DesiredGender = "Неважно";
            p1.IsApproved = true;

            studentmatching p2 = new studentmatching();

            p2.Id = 2;
            p2.Name = "Алекс";
            p2.Age = 19;
            p2.Gender = "Мужской";
            p2.Goal = "Дружба";
            p2.Language = "Английский";
            p2.DesiredLanguage = "Русский";
            p2.Interests = "Спорт, Бизнес";
            p2.InterestKeywords = new string[] { "Спорт", "Бизнес"};
            p2.DesiredGender = "Мужчина";
            p2.IsApproved = true;



            studentmatching p3 = new studentmatching();

            p3.Id = 3;
            p3.Name = "Анна";
            p3.Age = 18;
            p3.Gender = "Женский";
            p3.Goal = "Изучение языка";
            p3.Language = "Английский";
            p3.DesiredLanguage = "Русский";
            p3.Interests = "Музыка, готовка";
            p3.InterestKeywords = new string[] { "Музыка", "готовка" };
            p3.DesiredGender = "Неважно";
            p3.IsApproved = false;

            MatchingService matching = new MatchingService();
            /*int score12 = matching.CalculateScore(p1, p2);
            int score13 = matching.CalculateScore(p1, p3);
            MessageBox.Show(p2.Name + ": " + score12 + "\n" + p3.Name + ": " + score13);*/

            studentmatching[] students = { p1, p2, p3 };
            List<MatchResult> matches = matching.FindMatches(p1, students);
            foreach (MatchResult match in matches)
            {
                MessageBox.Show (match.Student.Name + ": " + match.Score); //
            }

            foreach (studentmatching p in students)
            {
                //MessageBox.Show(
                //"Имя: " + p.Name + "\n" +
                //"Возраст: " + p.Age + "\n" +
                //"Пол: " + p.Gender + "\n" +
                //"Цель знакомства: " + p.Goal + "\n" +
               // "Язык: " + p.Language + "\n" +
                //"Интересы: " + p.Interests;
                //);
            }
        }

    private void Banketa_Click(object sender, RoutedEventArgs e)
        {
           
            string name = Convert.ToString(TBname.Text);
            string name2 = Convert.ToString(TBname2.Text);
            string age = Convert.ToString(TBage.Text);
            string gender = CBpol.Text;
            string desiredGender = CBpolP.Text;
            if (!int.TryParse(age, out int validAge))
            {
                MessageBox.Show("Введите корректный возраст!");
                return;
            }
            string hobby = Convert.ToString(TBhobby.Text);
            var goal = CBGoal.SelectedItem as ComboBoxItem;
            string language = TBlanguage.Text.Trim();
            string desiredLanguage = TBdesiredlanguage.Text.Trim();
            if (goal == null || language.Length == 0 || language == "Ваш язык" ||
                desiredLanguage.Length == 0 || desiredLanguage == "Язык практики")
            {
                MessageBox.Show("Выберите цель общения и укажите оба языка.");
                return;
            }
           // var gender = CBpol.SelectedItem as ComboBoxItem;
            //var desiredgender = CBpol.SelectedItem as ComboBoxItem;
            //добавить как сверху функционал что обзательно

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            string folder = System.IO.Path.Combine(desktop, (string)goal.Tag);

            System.IO.Directory.CreateDirectory(folder);




            string idPath = System.IO.Path.Combine(desktop, "LastId.txt");//система id

            int id = 1;
            if (File.Exists(idPath))
            {
                id = Convert.ToInt32(File.ReadAllText(idPath)) + 1;
            }
            File.WriteAllText(idPath, id.ToString());//записать номер в файл








            using (StreamWriter sw = new StreamWriter(
                System.IO.Path.Combine(folder, id.ToString() + ".txt")))


            {
                sw.WriteLine(name);
                sw.WriteLine(name2);
                sw.WriteLine(age);
                sw.WriteLine(hobby);
                sw.WriteLine(goal.Content);
                sw.WriteLine(language);
                sw.WriteLine(desiredLanguage);
                sw.WriteLine(gender);
                sw.WriteLine(desiredGender);//узнатть че жт
                sw.WriteLine(id);


            }
            string path = System.IO.Path.Combine(folder, id.ToString() + ".txt");

            string[] lines = System.IO.File.ReadAllLines(path);
            studentmatching newStudent = new studentmatching();
            newStudent.Name = lines[0];//- 1 линия имя
            newStudent.Age = validAge;
            newStudent.Interests = lines[3];
            newStudent.Goal = lines[4];
            newStudent.Language = lines[5];
            newStudent.DesiredLanguage = lines[6];
            newStudent.Gender = lines[7];
            newStudent.DesiredGender = lines[8];



            newStudent.InterestKeywords = newStudent.Interests.Split(',');
            for (int i = 0; i < newStudent.InterestKeywords.Length; i++)
            {
                newStudent.InterestKeywords[i] = newStudent.InterestKeywords[i].Trim().ToLower();
            }


            Bdalee.Visibility = Visibility.Visible;
            Bdalee.Content = "Далее";
            Bdalee.HorizontalAlignment = HorizontalAlignment.Left;
            Bdalee.Width = 70;
            Bdalee.Height = 24;
            Bdalee.VerticalAlignment = VerticalAlignment.Top;
            Bdalee.Margin = new Thickness(458, 0, 0, 133);

            ModerationService moderation = new ModerationService();


            newStudent.IsApproved = moderation.CheckProfile(newStudent);

         
           // StudentStorage storage = new StudentStorage();
            //List<studentmatching> allStudents = storage.LoadStudents(); ПРОВЕРКА КОЛИЧЕСТВА АНКЕТ В ФАЙЛАХ
           // MessageBox.Show (allStudents.Count.ToString());

            /* if (newStudent.IsApproved == true)
             {
                 MessageBox.Show("Анкета одобрена!");
             }
             else
             {
                 MessageBox.Show("Анкета отклонена!");
             }*/


        }

    
    }
}
