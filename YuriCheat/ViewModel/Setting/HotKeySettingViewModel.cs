using System;
using System.Collections.Generic;
using System.IO;
using YuriCheat.Lib;
using YuriCheat.Model.Setting;
using YuriCheat.Model.Setting.Static;

namespace YuriCheat.ViewModel.Setting
{
    public class HotKeySettingViewModel
    {
        public List<HotKeySettingModel> HotKeyList { get; }
        
        public HotKeySettingViewModel()
        {
            HotKeyList = new List<HotKeySettingModel>();
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改等级",
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改攻击倍数",
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改防御倍数",
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改速度倍数",
            });
        }
    }
}