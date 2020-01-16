using YuriCheat.Model.UnitEdit;
using YuriCheat.ViewModel.UnitEdit.Page;

namespace YuriCheat.ViewModel.UnitEdit
{
    /// <summary>
    /// 单位编辑-视图模型
    /// </summary>
    public class UnitEditViewModel
    {
        public BuildingViewModel BuildingViewModel { get; }
        public InfantryViewModel InfantryViewModel { get; }
        public VehicleViewModel VehicleViewModel { get; }
        public AircraftViewModel AircraftViewModel { get; }
        public WarheadViewModel WarheadViewModel { get; }

        public UnitEditViewModel()
        {
            BuildingViewModel = new BuildingViewModel();
            InfantryViewModel = new InfantryViewModel();
            VehicleViewModel = new VehicleViewModel();
            AircraftViewModel = new AircraftViewModel();
            WarheadViewModel = new WarheadViewModel();
        }
    }
}