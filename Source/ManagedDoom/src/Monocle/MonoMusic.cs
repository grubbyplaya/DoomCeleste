using System;
using ManagedDoom.Audio;

namespace ManagedDoom.Monocle {
    public sealed class MonoMusic : IMusic, IDisposable {
        private Config config;
        private Wad wad;

        // private Bgm current;

        public MonoMusic(Config config, GameContent content, string sfPath) {
            this.config = config;
            this.wad = content.Wad;
        }

        public void StartMusic(Bgm bgm, bool loop) {
        }

        public void Dispose() {
            
        }

        public int MaxVolume {
            get {
                return 15;
            }
        }

        public int Volume {
            get {
                return 0;
            }

            set {
            }
        }
    }
}
