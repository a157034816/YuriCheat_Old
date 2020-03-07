using System.Windows.Forms;
using YuriCheat.Lib.CheatHelp;

namespace YuriCheat.Lib
{
    public static class YuriCheatHelp
    {
        /// <summary>
        /// 获取选中的单位数量
        /// </summary>
        /// <returns>数量</returns>
        public static int GetUnitsNum()
        {
            return (int)MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
        }

        public static int CheckUnitType(int unitAddr)
        {
            int buildingAddr = (int) MemoryControlHelp.ReadValue(unitAddr + 0x520, typeof(int));//建筑
            int infantryAddr = (int) MemoryControlHelp.ReadValue(unitAddr + 0x6C0, typeof(int));//步兵
            int vehicleAddr = (int) MemoryControlHelp.ReadValue(unitAddr + 0x6C4, typeof(int));//载具

            if (buildingAddr != 0 && buildingAddr != -1) //建筑
            {
                return 0;
            }
            else if (buildingAddr == -1 && vehicleAddr < 5000 && infantryAddr != 0) //步兵
            {
                return 1;
            }
            else if (buildingAddr == -1 && infantryAddr == -1) //载具
            {
                return 2;
            }
            else if (buildingAddr == -1 && infantryAddr != -1 && infantryAddr != 0) //飞机
            {
                return 3;
            }

            MessageBox.Show($"这个单位类型还没有记载\n如果有需要,请告诉作者\n这个是什么名称的单位并且截图给作者以下部分\nBuildingAddr:0x{buildingAddr:X8}\nInfantryAddr:0x{infantryAddr:X8}\nVehicleAddr:0x{vehicleAddr:X8}");
            return -1;
        }
    }
}