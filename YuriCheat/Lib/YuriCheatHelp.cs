using YuriCheat.Lib.CheatHelp;

namespace YuriCheat.Lib
{
    public static class YuriCheatHelp
    {
        /// <summary>
        /// 获取选中的单位数量
        /// </summary>
        /// <returns>数量</returns>
        public static int GetUnitsNum()
        {
            return (int)MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
        }
    }
}