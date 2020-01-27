using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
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

namespace YuriCheatServer
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel _mainViewModel;
        
        public MainWindow()
        {
            InitializeComponent();

            Global.MainWindow = this;

            _mainViewModel = new MainViewModel();


        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            _mainViewModel.Free();
        }
    }
}
