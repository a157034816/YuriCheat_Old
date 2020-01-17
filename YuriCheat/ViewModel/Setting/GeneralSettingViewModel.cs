using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.Model.Setting;

namespace YuriCheat.ViewModel.Setting
{
    public class GeneralSettingViewModel:INotifyPropertyChanged
    {
        public string GameName => Path.GetFileNameWithoutExtension(GamePath);
        public string GamePath
        {
            get { return Global.OptionConfig.Read("General", "gamemd路径"); }
            set
            {
                if (File.Exists(value))
                {
                    Global.OptionConfig.Write("General", "gamemd路径", value);
                }
                OnPropertyChanged(nameof(GamePath));
            }
        }

        public string Ra2Path
        {
            get { return Global.OptionConfig.Read("General", "ra2md路径"); }
            set
            {
                if (File.Exists(value))
                {
                    Global.OptionConfig.Write("General", "ra2md路径", value);
                }
                OnPropertyChanged(nameof(Ra2Path));
            }
        }

        public bool NoBoxRun
        {
            get => Global.OptionConfig.Read("General", "取消启动弹框","no") == "yes";
            set
            {
                Global.OptionConfig.Write("General", "取消启动弹框", value?"yes":"no");
                OnPropertyChanged(nameof(NoBoxRun));
            }
        }

        public bool IsWindowRun
        {
            get=>Global.OptionConfig.Read("General", "窗口化","no") == "yes";
            set
            {
                Global.OptionConfig.Write("General", "窗口化", value?"yes":"no");
                OnPropertyChanged(nameof(IsWindowRun));
            }
        }

        public bool TaskSpeedIsOk
        {
            get=>Global.OptionConfig.Read("General", "任务速度可调节","no") == "yes";
            set
            {
                Global.OptionConfig.Write("General", "任务速度可调节", value?"yes":"no");
                OnPropertyChanged(nameof(TaskSpeedIsOk));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        public GeneralSettingViewModel()
        {
            
        }
    }
}