using System;
using MonoMod.ModInterop;

namespace Celeste.Mod.DoomCeleste;

public class DoomCelesteModule : EverestModule {
    public static DoomCelesteModule Instance { get; private set; }

    public override Type SettingsType => typeof(DoomCelesteModuleSettings);
    public static DoomCelesteModuleSettings Settings => (DoomCelesteModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(DoomCelesteModuleSession);
    public static DoomCelesteModuleSession Session => (DoomCelesteModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(DoomCelesteModuleSaveData);
    public static DoomCelesteModuleSaveData SaveData => (DoomCelesteModuleSaveData) Instance._SaveData;

    public DoomCelesteModule() {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(DoomCelesteModule), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(DoomCelesteModule), LogLevel.Info);
#endif
    }

    public override void Load() {
        typeof(DoomCelesteExports).ModInterop(); // TODO: delete this line if you do not need to export any functions

        // TODO: apply any hooks that should always be active
    }

    public override void Unload() {
        // TODO: unapply any hooks applied in Load()
    }
}