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
            if (File.Exists("./公告.txt"))
            {
                string s = File.ReadAllText("./公告.txt");
                TB_公告.Text = s;
            }
        }
    }
}