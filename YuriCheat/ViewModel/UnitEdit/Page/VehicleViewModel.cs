using System.Collections.Generic;
using YuriCheat.Model.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 战车-视图模型
    /// </summary>
    public class VehicleViewModel
    {
        public List<VehicleModel> UnitList { get; }
        public int TypeTag { get; } = 1280;

        public VehicleViewModel()
        {
            UnitList = new List<VehicleModel>();
        }
    }
}