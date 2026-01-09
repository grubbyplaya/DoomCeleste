using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using ManagedDoom;
using ManagedDoom.Monocle;
using Monocle;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;

namespace Celeste.Mod.DoomCeleste.Entities;

[CustomEntity("DoomCeleste/DoomEntity")]
public class DoomEntity : Entity {
    private MonoDoom doom;

    public DoomEntity(EntityData data, Vector2 offset) : base(data.Position + offset) {
        // TODO: read properties from data        
        doom = new MonoDoom(new CommandLineArgs(new string[] {}));
        doom.InitDoom();

        Add(GFX.SpriteBank.Create("doomEntity"));
        Collider = new Hitbox(16, 16, -8, -8);
    }

    public override void Update() {
        base.Update();

        doom.GetInput();
        doom.UpdateDoom();
    }

    public override void Render() {
        base.Render();
        doom.RenderDoom();
    }
}