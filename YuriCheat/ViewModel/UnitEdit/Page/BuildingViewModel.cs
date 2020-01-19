using System.Collections.Generic;
using System.Text;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Model.UnitEdit;
using YuriCheat.View.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 建筑-视图模型
    /// </summary>
    public class BuildingViewModel:UnitEditBaseViewModel
    {
        public List<BuildingModel> UnitSysList { get; }
        public List<BuildingModel> UnitList { get; }
        public UnitType Type => UnitType.Building;
        public string TypeS => Type.ToString();
        public BuildingModel CurrentUnit { get; }

        public BuildingViewModel()
        {
            UnitSysList = new List<BuildingModel>();
            UnitList = new List<BuildingModel>();
        }
        
        public void GetUnits()
        {
            #region UnitSysList

            UnitSysList.Clear();

            //空char[]用于后面替换
            char[] emptyS = Encoding.ASCII.GetChars(new byte[] {0});

            //初始化对局的所有单位地址
            var 建筑列表指针 = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683C6C, typeof(int));

            int 单位模板指针;
            int 空白单位计数 = 0;
            for (int i = 0; i < 999; i++)
            {
                单位模板指针 = (int) MemoryControlHelp.ReadValue(建筑列表指针 + i * 4, typeof(int));
                string uiName = Encoding.ASCII.GetString(MemoryControlHelp.ReadBytes(单位模板指针 + 0x3D, 35)).TrimEnd(emptyS); /*0x3D*/
                if (uiName.Length != 0)
                {
                    var unit = new BuildingModel();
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
            
            #endregion
            
            
            #region UnitList

            UnitList.Clear();
            
            #endregion
        }
    }
}