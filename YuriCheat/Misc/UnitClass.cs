using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;

namespace YuriCheat.Misc
{
    public class UnitClass:INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private int _currentMemoryAddr;
        public byte[] Bytes;

        public int ID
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

        public int CurrentMemoryAddr
        {
            get => _currentMemoryAddr;
            set
            {
                _currentMemoryAddr = value;
                OnPropertyChanged("CurrentMemoryAddr");
            }
        }
        
        public UnitClass()
        {
            
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}