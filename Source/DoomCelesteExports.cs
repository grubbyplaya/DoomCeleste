using MonoMod.ModInterop;

namespace Celeste.Mod.DoomCeleste;

/// <summary>
/// Provides export functions for other mods to import.
/// If you do not need to export any functions, delete this class and the corresponding call
/// to ModInterop() in <see cref="DoomCelesteModule.Load"/>
/// </summary>
[ModExportName("DoomCeleste")]
public static class DoomCelesteExports {
    // TODO: add your mod's exports, if required
}