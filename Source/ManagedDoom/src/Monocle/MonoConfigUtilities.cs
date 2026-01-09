using System;
using System.IO;

namespace ManagedDoom.Monocle
{
    public static class MonoConfigUtilities
    {
        public static Config GetConfig() {
            var config = new Config(ConfigUtilities.GetConfigPath());

            if (!config.IsRestoredFromFile) {
                config.video_screenwidth = 320;
                config.video_screenheight = 200;
            }

            return config;
        }
    }
}