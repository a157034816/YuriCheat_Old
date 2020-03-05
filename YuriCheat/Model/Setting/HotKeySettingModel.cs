using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using YuriCheat.Annotations;
using YuriCheat.Lib.CheatHelp.HotKeyHelp;

namespace YuriCheat.Model.Setting
{
    public class HotKeySettingModel : INotifyPropertyChanged
    {
        private static int _hotKeyStartId = 100;
        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int HotKeyStartId { get; set; }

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

        public int _FunctionKey = 0;

        public bool CheckShift
        {
            get { return (FunctionKey & (int) ModifierKeys.Shift) == (int) ModifierKeys.Shift; }
            set
            {
                FunctionKey ^= (int) ModifierKeys.Shift;
                Check = !Check;
                Check = !Check;
            }
        }

        public bool CheckCtrl
        {
            get { return (FunctionKey & (int) ModifierKeys.Control) == (int) ModifierKeys.Control; }
            set
            {
                FunctionKey ^= (int) ModifierKeys.Control;
                Check = !Check;
                Check = !Check;
            }
        }

        public bool CheckAlt
        {
            get { return (FunctionKey & (int) ModifierKeys.Alt) == (int) ModifierKeys.Alt; }
            set
            {
                FunctionKey ^= (int) ModifierKeys.Alt;
                Check = !Check;
                Check = !Check;
            }
        }

        private bool 已注册 = false;

        public bool Check
        {
            get { return Global.OptionConfig.Read("HotKey", "启用" + Name, "no") == "yes"; }
            set
            {
                Global.OptionConfig.Write("HotKey", "启用" + Name, value ? "yes" : "no");
                if (value)
                {
                    if (!已注册)
                    {
                        HotKeyManager.RegisterHotKey(Global.MainWindow.Hwnd, HotKeyStartId = _hotKeyStartId++,
                            (ModifierKeys) (_FunctionKey != 0 ? _FunctionKey : FunctionKey),
                            (int) (_Key != Keys.None ? _Key : Key));
                    }
                    else
                    {
                        HotKeyManager.UnregisterHotKey(Global.MainWindow.Hwnd, HotKeyStartId);
                        HotKeyManager.RegisterHotKey(Global.MainWindow.Hwnd, HotKeyStartId = _hotKeyStartId++,
                            (ModifierKeys) (_FunctionKey != 0 ? _FunctionKey : FunctionKey),
                            (int) (_Key != Keys.None ? _Key : Key));
                    }

                    已注册 = true;
                }
                else
                {
                    HotKeyManager.UnregisterHotKey(Global.MainWindow.Hwnd, HotKeyStartId);
                    已注册 = false;
                }
            }
        }

        public IList<Keys> KeyList => Enum.GetValues(typeof(Keys)).Cast<Keys>().ToList();

        public Keys Key
        {
            get { return (Keys) Enum.ToObject(typeof(Keys), Convert.ToInt32(Global.OptionConfig.Read("HotKey", Name, "0"))); }
            set
            {
                Global.OptionConfig.Write("HotKey", Name, Convert.ToString((int) value));
                Check = !Check;
                Check = !Check;
            }
        }

        public Keys _Key = Keys.None;

        public delegate void ExecDelegate();

        public ExecDelegate Exec;

        public HotKeySettingModel()
        {
        }
    }
}