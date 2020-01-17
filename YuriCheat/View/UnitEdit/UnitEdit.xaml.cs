using System.Windows;
using System.Windows.Controls;
using YuriCheat.Lib;
using YuriCheat.ViewModel.UnitEdit;

namespace YuriCheat.View.UnitEdit
{
    public partial class UnitEditWindow : Window
    {
        private UnitEditViewModel _unitEditViewModel;

        public UnitEditWindow()
        {
            InitializeComponent();

            _unitEditViewModel = new UnitEditViewModel();
            TabControl.DataContext = _unitEditViewModel;
        }

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            MenuItem mi = sender as MenuItem;
            switch (mi.Header)
            {
                case "从游戏复制":
                    int num = YuriCheatHelp.GetUnitsNum();
                    switch (num)
                    {
                        case 0:
                            MessageBox.Show("当前没有单位被选中");
                            break;
                        case 1:
                            //TODO:这个地方做事情
                            break;
                        default:
                            MessageBox.Show("你选择了超过一个单位,意义变得不明确了");
                            break;
                    }

                    break;
                case "新建":

                    break;
                case "编辑":

                    break;
                case "删除":

                    break;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Visibility = Visibility.Hidden;
        }
    }
}

//namespace YuriCheat
//{
//    public partial class UnitClassEdit : Window
//    {
//        public UnitClassEdit()
//        {
//            InitializeComponent();
//
////            UnitClassDataGrid.ItemsSource = Global.UnitClassList.ToArray();
//        }
//
////        private void MIInsert_OnClick(object sender, RoutedEventArgs e)
////        {
////            int unitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
////            int unitAddr = (int) MemoryControlHelp.ReadValue(unitBase, typeof(int));
////            int unitClass = (int) MemoryControlHelp.ReadValue(unitAddr + 0x6C4, typeof(int));
////            byte[] bytes = MemoryControlHelp.ReadBytes(unitClass, 0xFFF);
////            UnitClass uc = new UnitClass()
////            {
////                Name = DateTime.Now.ToString(CultureInfo.CurrentCulture),
////                Bytes = bytes,
////            };
////            Global.UnitClassList.Add(uc);
////            SQLInsert sqlInsert = new SQLInsert().Table("unit_class").SetKV("name", uc.Name).SetKV("data", Convert.ToBase64String(uc.Bytes));
////            string sql = sqlInsert.Create();
////            int exec = Global.CheatDb.Exec(sql);
////            uc.ID = sqlInsert.GetLastId(Global.CheatDb.GetCommand(), exec);
////            UnitClassDataGrid.ItemsSource = Global.UnitClassList.ToArray();
////        }
////
////        private void MIEdit_OnClick(object sender, RoutedEventArgs e)
////        {
////            MessageBox.Show("还未完成此功能");
////        }
////
////        private void MIDelete_OnClick(object sender, RoutedEventArgs e)
////        {
////            UnitClass deleteUnitClass = null;
////            foreach (UnitClass unitClass in Global.UnitClassList)
////            {
////                if (unitClass.ID == ((UnitClass) UnitClassDataGrid.SelectedItem).ID)
////                {
////                    deleteUnitClass = unitClass;
////                    break;
////                }
////            }
////
////            if (deleteUnitClass != null)
////            {
////                //删除数据库记录
////                SQLDelete sqlDelete = new SQLDelete().Table("unit_class").Where($"id={deleteUnitClass.ID}");
////                string sql = sqlDelete.Create();
////                Global.CheatDb.Exec(sql);
////                //删除list中的UnitClass
////                Global.UnitClassList.Remove(deleteUnitClass);
////                //刷新
////                UnitClassDataGrid.ItemsSource = Global.UnitClassList.ToArray();
////            }
////        }
////
////        private void BTN获取并覆盖_OnClick(object sender, RoutedEventArgs e)
////        {
////            if (MessageBox.Show("确定要覆盖这一行数据吗", "询问", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
////            {
////                return;
////            }
////            Button btn = sender as Button;
////            UnitClass uc = Global.UnitClassList.Find(a => a.ID == (long) btn.Tag);
////            
////            int unitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
////            int unitAddr = (int) MemoryControlHelp.ReadValue(unitBase, typeof(int));
////            int unitClass = (int) MemoryControlHelp.ReadValue(unitAddr + 0x6C4, typeof(int));//找到单位模板内存地址
////            byte[] bytes = MemoryControlHelp.ReadBytes(unitClass, 0xFFF);
////            //更新修改器数据
////            uc.Bytes = bytes;
////            
////            
////            SQLUpdate sqlUpdate = new SQLUpdate().Table("unit_class").SetKV("data", Convert.ToBase64String(uc.Bytes)).Where($"id = {uc.ID}");
////            string sql = sqlUpdate.Create();
////            //更新游戏数据
////            Global.CheatDb.Exec(sql);
////        }
////
////        private void BTN赋予单位_OnClick(object sender, RoutedEventArgs e)
////        {
////            Button btn = sender as Button;
////            UnitClass uc = Global.UnitClassList.Find(a => a.ID == (long) btn.Tag);
////            
////            int unitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
////            int unitAddr = (int) MemoryControlHelp.ReadValue(unitBase, typeof(int));
////            MemoryControlHelp.WriteValue(unitAddr+0x6C4,uc.CurrentMemoryAddr);
////            MessageBox.Show("替换成功");
////        }
//    }
//}