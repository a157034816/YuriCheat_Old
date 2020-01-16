using System.Collections.Generic;
using YuriCheat.Model.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 飞行器-视图模型
    /// </summary>
    public class AircraftViewModel
    {
        public List<AircraftModel> UnitList { get; }
        public int TypeTag { get; } = 768;

        public AircraftViewModel()
        {
            UnitList = new List<AircraftModel>();
        }
    }
}