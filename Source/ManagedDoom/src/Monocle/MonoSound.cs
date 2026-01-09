using System;
using System.Runtime.InteropServices;
using ManagedDoom.Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace ManagedDoom.Monocle
{
    public sealed class MonoSound : ISound {

        struct ChannelData {
            public SoundEffectInstance instance;
            public Mobj source;
        }

        private Config config;
        private SoundEffect[] buffers;

        private ChannelData[] channels;

        public MonoSound(Config config, GameContent content) {
                this.config = config;
                config.audio_soundvolume = Math.Clamp(config.audio_soundvolume, 0, MaxVolume);

                buffers = new SoundEffect[DoomInfo.SfxNames.Length];
                channels = new ChannelData[16];

                // TODO: cache sounds
                for (var i = 0; i < DoomInfo.SfxNames.Length; i++) {
                    var name = "DS" + DoomInfo.SfxNames[i].ToString().ToUpper();
                    var lump = content.Wad.GetLumpNumber(name);
                    if (lump == -1) {
                        continue;
                    }

                    int sampleRate, sampleCount;
                    Span<byte> rawSamples = GetSamples(content.Wad, name, out sampleRate, out sampleCount);
                    short[] samples = new short[sampleCount];
                    for (int j = 0; j < sampleCount; j++) {
                        samples[j] = (short)((rawSamples[j] - 128) << 6);
                    }
                    
                    byte[] byteArray = new byte[samples.Length * 2];
                    Buffer.BlockCopy(samples, 0, byteArray, 0, byteArray.Length);
                    buffers[i] = new SoundEffect(byteArray, sampleRate, (AudioChannels)1);
                }
        }
        
        private static Span<byte> GetSamples(Wad wad, string name, out int sampleRate, out int sampleCount) {
            var data = wad.ReadLump(name);

            if (data.Length < 8)
            {
                sampleRate = -1;
                sampleCount = -1;
                return null;
            }

            sampleRate = BitConverter.ToUInt16(data, 2);
            sampleCount = BitConverter.ToInt32(data, 4);

            var offset = 8;

            if (sampleCount > 0) {
                return data.AsSpan(offset, sampleCount);
            } else {
                return Span<byte>.Empty;
            }
        }

        public void SetListener(Mobj listerner) {
        }

        public void Update() {
            for (int i = 0; i < channels.Length; i++) {
                if ((channels[i].instance != null) && (channels[i].instance.State == SoundState.Stopped)) {
                    channels[i].instance.Dispose();
                    channels[i].source = null;
                    channels[i].instance = null;
                }
            }
        }

        public void StartSound(Sfx sfx) {
            buffers[(int)sfx].CreateInstance().Play();
        }

        public void StartSound(Mobj mobj, Sfx sfx, SfxType type) {
            StartSound(mobj, sfx, type, 100);
        }

        public void StartSound(Mobj mobj, Sfx sfx, SfxType type, int volume) {
            SoundEffect data = buffers[(int)sfx];
            if (data == null) {
                return;
            }

            for (int i = 0; i < channels.Length; i++) {
               if (channels[i].source == null) {
                    channels[i] = new ChannelData{instance = data.CreateInstance(), source = mobj};
                    channels[i].instance.Volume = volume / 127f;
                    channels[i].instance.Play();
                    break;
                } 
            }
        }

        public void StopSound(Mobj mobj) {
            for (int i = 0; i < channels.Length; i++) {
                if (channels[i].source == mobj) {
                    channels[i].instance.Stop();
                    channels[i].instance.Dispose();
                    channels[i].instance = null;
                    channels[i].source = null;
                }
            }
        }

        public void Reset() {
            for (int i = 0; i < channels.Length; i++) {
                if (channels[i].instance != null) {
                    channels[i].instance.Stop();
                }
            }

            channels = new ChannelData[16];
        }

        public void Pause() {
            for (int i = 0; i < channels.Length; i++) {
                if (channels[i].instance != null) {
                    channels[i].instance.Pause();
                }
            }
        }

        public void Resume() {
            for (int i = 0; i < channels.Length; i++) {
                if (channels[i].instance != null) {
                    channels[i].instance.Resume();
                }
            }
        }

        public void Dispose() {
            for (int i = 0; i < channels.Length; i++) {
                if (channels[i].instance != null) {
                    channels[i].instance.Stop();
                    channels[i].instance.Dispose();
                    channels[i].instance = null;
                    channels[i].source = null;
                }
            }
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