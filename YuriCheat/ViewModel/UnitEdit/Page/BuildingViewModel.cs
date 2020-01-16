using System.Collections.Generic;
using YuriCheat.Model.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 建筑-视图模型
    /// </summary>
    public class BuildingViewModel
    {
        public List<BuildingModel> UnitList { get; }
        public int TypeTag { get; } = 0;

        public BuildingViewModel()
        {
            UnitList = new List<BuildingModel>();
        }
    }
}