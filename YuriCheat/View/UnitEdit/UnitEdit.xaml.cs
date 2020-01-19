using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using YuriCheat.Lib;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Model.UnitEdit;
using YuriCheat.ViewModel.UnitEdit;
using YuriCheat.ViewModel.UnitEdit.Page;

namespace YuriCheat.View.UnitEdit
{
    
    public enum UnitType
    {
        /*建筑*/
        Building = 0,

        /*步兵*/
        Infantry = 32512,

        /*战车*/
        Vehicle = 1280,

        /*飞行器*/
        Aircraft = 768,

        /*武器*/
        Warhead,
    }
    
    
    public partial class UnitEditWindow : Window
    {
        public UnitEditViewModel UnitEdit { get; }

        public UnitEditBaseViewModel CurrentViewModel { get; set; }

        public UnitEditWindow()
        {
            InitializeComponent();

            UnitEdit = new UnitEditViewModel();
            TabControl.DataContext = UnitEdit;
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
                case "编辑":

                    break;
                case "删除":

                    break;
                case "测试":
                    break;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Visibility = Visibility.Hidden;
        }

        private void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox lb = sender as ListBox;
            Console.WriteLine(lb.Tag);
        }

        private void TabControl_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                TabItem ti = e.AddedItems[0] as TabItem;
                switch (ti.Header)
                {
                    case "主页":
                        CurrentViewModel = null;
                        break;
                    case "建筑":
                        CurrentViewModel = UnitEdit.Building;
                        break;
                    case "步兵":
                        CurrentViewModel = UnitEdit.Infantry;
                        break;
                    case "战车":
                        CurrentViewModel = UnitEdit.Vehicle;
                        break;
                    case "飞行器":
                        CurrentViewModel = UnitEdit.Aircraft;
                        break;
                }
            }
        }

        private void MenuItem_SubmenuOpened(object sender, RoutedEventArgs e)
        {
            MenuItem mi = sender as MenuItem;
            switch (mi.Header)
            {
                case "新建":
                    SP.DataContext = CurrentViewModel;
                    break;
            }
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