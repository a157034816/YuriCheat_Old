using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Input;
using YuriCheat.Lib;
using YuriCheat.Lib.CheatHelp.HotKeyHelp;
using YuriCheat.Model.Setting;

namespace YuriCheat.ViewModel.Setting
{
    public class HotKeySettingViewModel
    {
        public List<HotKeySettingModel> HotKeyList { get; }
        public List<HotKeySettingModel> AndNumberPanelHotKeyList { get; }


        public HotKeySettingViewModel()
        {
            HotKeyList = new List<HotKeySettingModel>();
            AndNumberPanelHotKeyList = new List<HotKeySettingModel>();
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改等级",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "等级"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "转移控制",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "占为己有"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改攻击倍数",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "攻击倍数"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改防御倍数",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "防御倍数"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "修改速度倍数",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "速度倍数"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "改变单位",
                Exec = () => { Global.MainWindow.Button_OnClickEx("修改", "改变单位"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "超武生成器",
                Exec = () => { Global.MainWindow.Button_OnClickEx("激活超武"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "召唤单位",
                Exec = () => { Global.MainWindow.Button_OnClickEx("召唤"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "复制",
                Exec = () => { Global.MainWindow.Button_OnClickEx("复制"); }
            });
            HotKeyList.Add(new HotKeySettingModel()
            {
                Name = "粘贴",
                Exec = () => { Global.MainWindow.Button_OnClickEx("粘贴"); }
            });

            #region 队列召唤(预设召唤)

            int a = (int) Keys.NumPad0;
            for (int i = a; i < a + 10; i++)
            {
                int s = i - a;
                HotKeySettingModel model = new HotKeySettingModel()
                {
                    Name = "召唤队列" + s,
                    _FunctionKey = 3,
                    _Key = (Keys) i,
                    Exec = () => { Global.MainWindow.队列召唤(s); }
                };
                AndNumberPanelHotKeyList.Add(model);
            }

            #endregion
        }
    }
}