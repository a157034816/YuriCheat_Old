using System.IO;
using System.Windows;

namespace YuriCheat
{
    public partial class AnnouncementWindow : Window
    {
        public AnnouncementWindow()
        {
            InitializeComponent();

            Init();
        }

        private void Init()
        {
            string s = File.ReadAllText("./公告.txt");
            TB_公告.Text = s;
        }
    }
}