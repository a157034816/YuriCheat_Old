using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.Lib.CheatHelp;

namespace YuriCheat.Model.UnitEdit
{
    public sealed class UnitClassModel : INotifyPropertyChanged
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
                    _currentMemoryAddr = MemoryControlHelp.AllocAndWriteMemory(Bytes);
                }

                return _currentMemoryAddr;
            }
            set
            {
                _currentMemoryAddr = value;
                OnPropertyChanged("CurrentMemoryAddr");
            }
        }

        public UnitClassModel()
        {
        }

        ~UnitClassModel()
        {
            Console.WriteLine(123);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}