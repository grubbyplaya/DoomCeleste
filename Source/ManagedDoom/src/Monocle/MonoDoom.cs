using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using Celeste;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace ManagedDoom.Monocle {
    public class MonoDoom : IDisposable {
        private CommandLineArgs args;

        private Config config;
        private GameContent content;

        private MonoVideo video;
        private MonoSound sound;
        private MonoMusic music;
        private MonoUserInput userInput;

        private Doom doom;

        private int fpsScale;
        private int frameCount;

        private Exception exception;

        private GraphicsDevice device;
        private RenderTarget2D frame;
        private SpriteBatch spriteBatch;

        public MonoDoom(CommandLineArgs args) {
            this.args = args;
            content = new GameContent(args);
            
            config = new Config();
            config.video_screenwidth = 320;
            config.video_screenheight = 200;
            config.video_highresolution = false;

            device = Engine.Instance.GraphicsDevice;
            spriteBatch = new SpriteBatch(device);
        }

        public void InitDoom() {
            video = new MonoVideo(config, content);
            sound = new MonoSound(config, content);
            music = new MonoMusic(config, content, "DoomCeleste.sf2");
            userInput = new MonoUserInput(config, false);

            doom = new Doom(args, config, content, video, sound, music, userInput);
            frame = video.InitFrame(device);
            video.SetSpriteBatch(spriteBatch);

            fpsScale = args.timedemo.Present ? 1 : config.video_fpsscale;
            frameCount = -1;
        }

        public void UpdateDoom() {
            frameCount++;
            if (frameCount % fpsScale == 0) {
                if (doom.Update() == UpdateResult.Completed) {
                    EndDoom();
                }
            }
        }

        public void GetInput() {
            if (Input.Jump.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Enter));
            } else if (Input.Jump.Released) {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Enter));
            }
            
            if (Input.Dash.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.LControl));
            } else if (Input.Dash.Released) {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.LControl));                
            }
             
            if (Input.Grab.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Space));
            } else if (Input.Grab.Released) {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Space));             
            }

            if (Input.MenuLeft.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Left));                
            } else {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Left));
            }
            
            if (Input.MenuRight.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Right));                
            } else {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Right));
            }
            
            if (Input.MenuDown.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Down));                
            } else {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Down));
            }
            
            if (Input.MenuUp.Pressed) {
                doom.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Up));                
            } else {
                doom.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Up));
            }
        }

        public void RenderDoom() {
            try {
                RenderTarget2D originalTarget = device.GetRenderTargets().Length > 0 ? device.GetRenderTargets()[0].RenderTarget as RenderTarget2D : null;
                device.SetRenderTarget(frame);
                var frameFrac = Fixed.FromInt(frameCount % fpsScale + 1) / fpsScale;
                video.Render(doom, frameFrac);
                device.SetRenderTarget(originalTarget);
                
                spriteBatch.Begin();
                spriteBatch.Draw(frame, new Microsoft.Xna.Framework.Vector2(0, 0), Color.White);
                spriteBatch.End();
            } catch (Exception e) {
                exception = e;
                
            }
        }

        public void EndDoom() {
            if (userInput != null) {
                userInput.Dispose();
                userInput = null;
            }

            if (music != null) {
                music.Dispose();
                music = null;
            }

            if (sound != null) {
                sound.Dispose();
                sound = null;
            }

            if (video != null) {
                video.Dispose();
                video = null;
            }
        }

        public void Dispose ()
        {
            
        }
        
    }
}