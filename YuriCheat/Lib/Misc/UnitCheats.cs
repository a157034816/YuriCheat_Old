using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;

namespace YuriCheat.Lib.Misc
{
    public class UnitsCheat:INotifyPropertyChanged
    {
        public int GeneralHeigth { get; set; }

        public int Level { get; set; }

        public long Attack { get; set; }
        public long Armor { get; set; }

        public long Speed { get; set; }

        public UnitsCheat()
        {
            GeneralHeigth = 20;
            //
            Level = 0;
            //
            Attack = 1;
            //
            Armor = 1;
            //
            Speed = 1;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}