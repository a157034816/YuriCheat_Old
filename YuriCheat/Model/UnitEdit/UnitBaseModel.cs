using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;

namespace YuriCheat.Model.UnitEdit
{
    public class AttrClass
    {
        public string Name;
        public object Value;
    }

    /// <summary>
    /// 单位-基类模型
    /// </summary>
    public class UnitBaseModel : INotifyPropertyChanged
    {
        #region 修改器需要

        private int _address;

        /// <summary>
        /// 单位模板指针
        /// </summary>
        public int Address
        {
            get => _address;
            set { _address = value; }
        }
        
        public int Id { get; set; }

        public string Info => $"ID:{Id},名称:{Name},翻译:{名称}";

        #endregion

        #region 自带属性

        public string Name { get; set; }
        public string UIName { get; set; }

        public List<AttrClass> Attrlist = new List<AttrClass>();

//        public object this[string key]
//        {
//            get { return Attrlist.Find(x => x.Name == key).Value; }
//            set
//            {
//                if (key == "Strength")
//                {
//                    if (GetTranslateName("属性", key) == (string) this[key])
//                    {
//                    }
//                }
//            }
//        }

        #endregion


        #region 自定义属性

        public string 名称
        {
            get { return $"{GetTranslateName("名称", Name, Name)}"; }
            set
            {
                Global.TranslateConfig.Write("名称", Name, value);
                OnPropertyChanged("名称");
            }
        }

        #endregion


        #region 通知函数

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        public UnitBaseModel()
        {
        }

        /// <summary>
        /// 寻找翻译,优先自己的翻译,如果没有自己的翻译的话,就寻找作者自带的翻译
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private static string GetTranslateName(string section, string key, string defaultValue = "")
        {
            string dValue = Global.TranslateSysConfig.Read(section, key, defaultValue);
            string v = Global.TranslateConfig.Read(section, key, dValue);
            return v == "" ? dValue : v;
        }
    }
}