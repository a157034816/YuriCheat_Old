using System;
using System.Data.SQLite;
using System.Windows;
using YuriCheat.CheatHelp;
using YuriCheat.Lib.SQLHelp;
using YuriCheat.Misc;

namespace YuriCheat
{
    public partial class UnitClassEdit : Window
    {
        public UnitClassEdit()
        {
            InitializeComponent();

            UnitClassDataGrid.ItemsSource = Global.UnitClassList;
        }

        private void MIInsert_OnClick(object sender, RoutedEventArgs e)
        {
            int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
            int UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase, typeof(int));
            int UnitClass = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
            byte[] bytes = MemoryControlHelp.ReadBytes(UnitClass, 0xFFF);
            string sql = new SQLInsert().Table("unit_class").SetKV("name", "").SetKV("data", Convert.ToBase64String(bytes)).Create();
            Global.CheatDb.Exec(sql);
        }

        private void MIEdit_OnClick(object sender, RoutedEventArgs e)
        {
            
        }

        private void MIDelete_OnClick(object sender, RoutedEventArgs e)
        {
            
        }
    }
}