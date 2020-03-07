using YuriCheat.Model.UnitEdit;
using YuriCheat.ViewModel.UnitEdit.Page;

namespace YuriCheat.ViewModel.UnitEdit
{

    /// <summary>
    /// 单位编辑-视图模型
    /// </summary>
    public class UnitEditViewModel
    {
        /// <summary>
        /// 建筑
        /// </summary>
        public BuildingViewModel Building { get; }
        /// <summary>
        /// 步兵
        /// </summary>
        public InfantryViewModel Infantry { get; }
        /// <summary>
        /// 载具
        /// </summary>
        public VehicleViewModel Vehicle { get; }
        /// <summary>
        /// 飞行器
        /// </summary>
        public AircraftViewModel Aircraft { get; }
//        public WarheadViewModel Warhead { get; }

        public UnitEditViewModel()
        {
            Building = new BuildingViewModel();
            Infantry = new InfantryViewModel();
            Vehicle = new VehicleViewModel();
            Aircraft = new AircraftViewModel();
//            Warhead = new WarheadViewModel();
        }
    }
}