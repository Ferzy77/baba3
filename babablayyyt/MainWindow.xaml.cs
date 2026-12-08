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
            p1.Interests = "Спорт";

            studentmatching p2 = new studentmatching();

            p2.Id = 2;
            p2.Name = "Алекс";
            p2.Age = 19;
            p2.Gender = "Мужской";
            p2.Goal = "Дружба";
            p2.Language = "Английский";
            p2.Interests = "Спорт";


            studentmatching p3 = new studentmatching();

            p3.Id = 3;
            p3.Name = "Анна";
            p3.Age = 18;
            p3.Gender = "Женский";
            p3.Goal = "Изучение языка";
            p3.Language = "Английский";
            p3.Interests = "Музыка";

            studentmatching[] students = { p1, p2, p3 };

            foreach (studentmatching p in students)
            {
                MessageBox.Show(
                    "Имя: " + p.Name + "\n" +
                    "Возраст: " + p.Age + "\n" +
                    "Пол: " + p.Gender + "\n" +
                    "Цель знакомства: " + p.Goal + "\n" +
                    "Язык: " + p.Language + "\n" +
                    "Интересы: " + p.Interests
                );
            }
        }

        private void Banketa_Click(object sender, RoutedEventArgs e)
        {

            string name = Convert.ToString(TBname.Text);
            string name2 = Convert.ToString(TBname2.Text);
            string age = Convert.ToString(TBage.Text);
            string hobby = Convert.ToString(TBhobby.Text);
            string per = "";
            if (ayz.IsChecked == true)
            { per = "ayz"; }
            if (dryg.IsChecked == true)
            { per = "dryg"; }
            if (kyltyra.IsChecked == true)
            { per = "kyltyra"; }


            using (StreamWriter sw = new StreamWriter(@"C:\Users\User\Desktop\" + per + "\\" + name + ".txt"))
                {
                    sw.WriteLine(name);
                    sw.WriteLine(name2);
                    sw.WriteLine(age);
                    sw.WriteLine(hobby);


                }


            Bdalee.Visibility = Visibility.Visible;
            Bdalee.Content = "Далее";
            Bdalee.HorizontalAlignment = HorizontalAlignment.Left;
            Bdalee.Width = 70;
            Bdalee.Height = 24;
            Bdalee.VerticalAlignment = VerticalAlignment.Top;
            Bdalee.Margin = new Thickness(458, 0, 0, 133);


        }

    
    }
}
