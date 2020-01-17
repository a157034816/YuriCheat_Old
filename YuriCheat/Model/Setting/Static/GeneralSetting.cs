using System.IO;

namespace YuriCheat.Model.Setting.Static
{
    public static class GeneralSetting
    {
        public static string GameName => Path.GetFileNameWithoutExtension(GamePath);

        public static string GamePath
        {
            get => Global.OptionConfig.Read("General", "gamemd路径");
            set => Global.OptionConfig.Write("General", "gamemd路径", value);
        }

        public static string Ra2Path
        {
            get => Global.OptionConfig.Read("General", "ra2md路径");
            set => Global.OptionConfig.Write("General", "ra2md路径", value);
        }

        public static bool NoBoxRun
        {
            get => Global.OptionConfig.Read("General", "取消启动弹框","no") == "yes";
            set => Global.OptionConfig.Write("General", "取消启动弹框", value?"yes":"no");
        }
    }
}