using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using YuriCheat.Annotations;

namespace YuriCheat.Model.Setting
{
    public class HotKeySettingModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public string Name { get; set; }

        private int _functionKey
        {
            get { return Convert.ToInt32(Global.OptionConfig.Read("HotKey", Name + "功能键", "0")); }
            set { Global.OptionConfig.Write("HotKey", Name + "功能键", Convert.ToString(value)); }
        }

        public int FunctionKey
        {
            get => _functionKey;
            set
            {
                _functionKey = value;
                OnPropertyChanged("CheckShift");
                OnPropertyChanged("CheckCtrl");
                OnPropertyChanged("CheckAlt");
            }
        }

        public bool CheckShift
        {
            get { return (FunctionKey & (int) ModifierKeys.Shift) == (int) ModifierKeys.Shift; }
            set { FunctionKey ^= (int) ModifierKeys.Shift; }
        }

        public bool CheckCtrl
        {
            get { return (FunctionKey & (int) ModifierKeys.Control) == (int) ModifierKeys.Control; }
            set { FunctionKey ^= (int) ModifierKeys.Control; }
        }

        public bool CheckAlt
        {
            get { return (FunctionKey & (int) ModifierKeys.Control) == (int) ModifierKeys.Control; }
            set { FunctionKey ^= (int) ModifierKeys.Control; }
        }

        public bool Check
        {
            get { return Global.OptionConfig.Read("HotKey", "启用"+Name, "no") == "yes"; }
            set { Global.OptionConfig.Write("HotKey", "启用"+Name, value ? "yes" : "no"); }
        }

        public HotKeySettingModel()
        {
        }
    }
}