using System.Collections.Generic;
using YuriCheat.Model.UnitEdit;

namespace YuriCheat.ViewModel.UnitEdit.Page
{
    /// <summary>
    /// 步兵-视图模型
    /// </summary>
    public class InfantryViewModel
    {
        public List<InfantryModel> UnitList { get; }
        public int TypeTag { get; } = 32512;

        public InfantryViewModel()
        {
            UnitList = new List<InfantryModel>();

            LoadUnitAddress();
        }

        private void LoadUnitAddress()
        {
            
        }
    }
}