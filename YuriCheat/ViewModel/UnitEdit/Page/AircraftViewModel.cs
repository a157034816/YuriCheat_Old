using System.Collections.Generic;
using System.Text;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Model.UnitEdit;
using YuriCheat.View.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 飞行器-视图模型
    /// </summary>
    public class AircraftViewModel:UnitEditBaseViewModel
    {
        public List<AircraftModel> UnitSysList { get; }
        public List<AircraftModel> UnitList { get; }
        public UnitType Type=>UnitType.Aircraft;
        public string TypeS => Type.ToString();
        public AircraftModel CurrentUnit { get; }

        public AircraftViewModel()
        {
            UnitSysList = new List<AircraftModel>();
            UnitList = new List<AircraftModel>();
        }

        public void GetUnits()
        {
            UnitSysList.Clear();

            //空char[]用于后面替换
            char[] emptyS = Encoding.ASCII.GetChars(new byte[] {0});

            //初始化对局的所有单位地址
            var 飞行器列表指针 = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68B21C, typeof(int));

            int 单位模板指针;
            int 空白单位计数 = 0;
            for (int i = 0; i < 200; i++)
            {
                单位模板指针 = (int) MemoryControlHelp.ReadValue(飞行器列表指针 + i * 4, typeof(int));
                string uiName = Encoding.ASCII.GetString(MemoryControlHelp.ReadBytes(单位模板指针 + 0x3D, 35)).TrimEnd(emptyS); /*0x3D*/
                if (uiName.Length != 0)
                {
                    var unit = new AircraftModel();
                    unit.Address = 单位模板指针;
                    unit.Id = i;
                    unit.Name = Encoding.ASCII.GetString(MemoryControlHelp.ReadBytes(单位模板指针 + 0x24, 25)).TrimEnd(emptyS); /*0x24*/
                    unit.UIName = uiName;
                    UnitSysList.Add(unit);
                    空白单位计数 = 0; //重新计数
                }
                else
                {
                    if (++空白单位计数 == 5)
                    {
                        break;
                    }
                }
            }
        }
    }
}