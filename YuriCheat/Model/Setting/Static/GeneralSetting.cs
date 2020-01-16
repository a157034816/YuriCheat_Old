using System.IO;

namespace YuriCheat.Model.Setting.Static
{
    public static class GeneralSetting
    {
        public static string GameName => Path.GetFileNameWithoutExtension(GamePath);

        public static string GamePath
        {
            get => Global.Config.Read("配置", "gamemd路径");
            set => Global.Config.Write("配置", "gamemd路径", value);
        }

        public static string Ra2Path
        {
            get => Global.Config.Read("配置", "ra2md路径");
            set => Global.Config.Write("配置", "ra2md路径", value);
        }

        public static bool NoBoxRun
        {
            get => Global.Config.Read("配置", "取消启动弹框","no") == "yes";
            set => Global.Config.Write("配置", "取消启动弹框", value?"yes":"no");
        }

        public static bool NoBoxFind
        {
            get => Global.Config.Read("配置", "取消寻找弹框","no") == "yes";
            set => Global.Config.Write("配置", "取消寻找弹框", value?"yes":"no");
        }
    }
}