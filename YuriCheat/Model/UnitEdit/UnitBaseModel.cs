using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;

namespace YuriCheat.Model.UnitEdit
{
    /// <summary>
    /// 单位-基类模型
    /// </summary>
    public class UnitBaseModel:INotifyPropertyChanged
    {

        #region 通知函数
        
        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        #endregion
    }
}