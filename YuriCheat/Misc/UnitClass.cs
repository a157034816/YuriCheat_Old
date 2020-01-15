using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.CheatHelp;
using YuriCheat.Lib;
using YuriCheat.Lib.SQLHelp;

namespace YuriCheat.Misc
{
    public class UnitClass : INotifyPropertyChanged
    {
        private long _id;
        private string _name;
        private int _currentMemoryAddr;
        public byte[] Bytes;

        public long ID
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged("ID");
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged("Name");
            }
        }

        public string CurrentMemoryAddrHex => $"{CurrentMemoryAddr:X8}";

        public int CurrentMemoryAddr
        {
            get
            {
                if (_currentMemoryAddr == default)
                {
                    _currentMemoryAddr = MemoryControlHelp.AllocAndWriteBytes(Bytes);
                }

                return _currentMemoryAddr;
            }
            set
            {
                _currentMemoryAddr = value;
                OnPropertyChanged("CurrentMemoryAddr");
            }
        }

        public UnitClass()
        {
        }

        ~UnitClass()
        {
            Console.WriteLine(123);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}