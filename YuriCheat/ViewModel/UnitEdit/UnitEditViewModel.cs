using YuriCheat.Model.UnitEdit;
using YuriCheat.ViewModel.UnitEdit.Page;

namespace YuriCheat.ViewModel.UnitEdit
{

    /// <summary>
    /// 单位编辑-视图模型
    /// </summary>
    public class UnitEditViewModel
    {
        public BuildingViewModel Building { get; }
        public InfantryViewModel Infantry { get; }
        public VehicleViewModel Vehicle { get; }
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