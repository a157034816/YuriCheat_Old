using System.Collections.Generic;
using YuriCheat.Model.Setting;

namespace YuriCheat.ViewModel.Setting
{
    public class SettingViewModel
    {
        public GeneralSettingModel General { get; }

        public SettingViewModel()
        {
            General = new GeneralSettingModel();//通用设置
        }
    }
}