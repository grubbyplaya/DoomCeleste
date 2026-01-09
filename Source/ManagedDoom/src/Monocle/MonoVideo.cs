using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MDraw = Monocle.Draw;
using ManagedDoom.Video;
using System.Runtime.InteropServices;

namespace ManagedDoom.Monocle {
    public sealed class MonoVideo : IVideo, IDisposable {
        private Renderer renderer;
        private SpriteBatch spriteBatch;

        private Texture2D texture;
        private byte[] rawTextureData;
        private byte[] flippedTextureData;


        public MonoVideo(Config config, GameContent content) {
            renderer = new Renderer(config, content);
            rawTextureData = new byte[4 * renderer.Width * renderer.Height];
            flippedTextureData = new byte[4 * renderer.Width * renderer.Height];
        }

        public RenderTarget2D InitFrame(GraphicsDevice device) {
            texture = new Texture2D(device, renderer.Width, renderer.Height, false, SurfaceFormat.Color);
            return new(device, renderer.Width, renderer.Height, false, SurfaceFormat.Color, DepthFormat.None);
        }

        public void SetSpriteBatch(SpriteBatch spriteBatch) {
            this.spriteBatch = spriteBatch;      
        }

        public void Render(Doom doom, Fixed frameFrac) {
            renderer.Render(doom, rawTextureData, frameFrac);

            for (int y = 0; y < 200; y++) {
                for (int x = 0; x < 320; x++) {
                    flippedTextureData[(y*320 + x)*4 + 0] = rawTextureData[(x*200 + y)*4 + 0];
                    flippedTextureData[(y*320 + x)*4 + 1] = rawTextureData[(x*200 + y)*4 + 1];
                    flippedTextureData[(y*320 + x)*4 + 2] = rawTextureData[(x*200 + y)*4 + 2];
                    flippedTextureData[(y*320 + x)*4 + 3] = rawTextureData[(x*200 + y)*4 + 3];
                }                
            }

            texture.SetData(flippedTextureData);
            
            spriteBatch.Begin();
            spriteBatch.Draw(texture, new Vector2(0, 0), Color.White);
            spriteBatch.End();
        }

        public void InitializeWipe() {
            renderer.InitializeWipe();
        }
          
        public bool HasFocus() {
            return true;
        }

        public void Dispose() {
            
        }

        public int WipeBandCount => renderer.WipeBandCount;
        public int WipeHeight => renderer.WipeHeight;

        public int MaxWindowSize => renderer.MaxWindowSize;

        public int WindowSize {
            get => renderer.WindowSize;
            set => renderer.WindowSize = value;
        }

        public bool DisplayMessage {
            get => renderer.DisplayMessage;
            set => renderer.DisplayMessage = value;
        }

        public int MaxGammaCorrectionLevel => renderer.MaxGammaCorrectionLevel;

        public int GammaCorrectionLevel {
            get => renderer.GammaCorrectionLevel;
            set => renderer.GammaCorrectionLevel = value;
        }
    }
}