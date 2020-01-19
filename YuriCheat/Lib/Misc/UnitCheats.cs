using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;

namespace YuriCheat.Lib.Misc
{
    public class UnitsCheat : INotifyPropertyChanged
    {
        private int GeneralHeigth { get; set; }

        public int Level { get; set; }

        private double _attack;

        public double Attack
        {
            get => _attack;
            set
            {
                if (value < 0)
                {
                    _speed = 0.1f;
                }
                else
                {
                    _attack = value;
                }
            }
        }

        private double _armor;

        public double Armor
        {
            get => _armor;
            set
            {
                if (value < -1)
                {
                    _armor = -1;
                }
                else
                {
                    _armor = value;
                }
            }
        }

        private double _speed;

        public double Speed
        {
            get => _speed;
            set
            {
                if (value < 0)
                {
                    _speed = 0.1f;
                }
                else if (value > 5)
                {
                    _speed = 5f;
                }
                else
                {
                    _speed = value;
                }
            }
        }

        public UnitsCheat()
        {
            GeneralHeigth = 20;
            Level = 2;
            Attack = 1;
            Armor = 1;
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