using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.Model.Setting;
using YuriCheat.Model.Setting.Static;

namespace YuriCheat.ViewModel.Setting
{
    public class GeneralSettingViewModel:INotifyPropertyChanged
    {
        public string GamePath
        {
            get { return GeneralSetting.GamePath; }
            set
            {
                OnPropertyChanged(nameof(GamePath));
            }
        }

        public string Ra2Path
        {
            get { return GeneralSetting.Ra2Path; }
            set
            {
                OnPropertyChanged(nameof(Ra2Path));
            }
        }

        public bool NoBoxRun
        {
            get => GeneralSetting.NoBoxRun;
            set
            {
                GeneralSetting.NoBoxRun = value;
                OnPropertyChanged(nameof(NoBoxRun));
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