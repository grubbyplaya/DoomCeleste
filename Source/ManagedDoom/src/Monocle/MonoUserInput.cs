using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using Celeste;
using ManagedDoom.UserInput;

namespace ManagedDoom.Monocle {
    public sealed class MonoUserInput : IUserInput {

        private Config config;
        private bool useMouse;
        
        private bool[] weaponKeys;
        private int turnHeld;

        private static readonly int[] weaponIndices = {0, 0, 1, 2, 2, 3, 4, 5, 6};

        private int weaponIndex = 0;
    
        public MonoUserInput(Config config, bool useMouse) {
            this.config = config;
            this.useMouse = useMouse;
            weaponKeys = new bool[7];
        }

        public void BuildTicCmd(TicCmd cmd) {
            var keyForward = Input.MoveY < 0 ? true : false;
            var keyBackward = Input.MoveY > 0 ? true : false;
            var keyStrafeLeft = false;
            var keyStrafeRight = false;
            var keyTurnLeft = Input.MoveX < 0 ? true : false;
            var keyTurnRight = Input.MoveX > 0 ? true : false;
            var keyFire = Input.Dash.Pressed ? true : false;
            var keyUse = Input.Grab.Pressed ? true : false;
            var keyRun = Input.Grab.Check ? true : false;
            var keyStrafe = false;

            
            for (int i = 0; i < weaponKeys.Length; i++) {
                weaponKeys[i] = false;
            }

            if (Input.MenuLeft.Check && Input.Jump.Pressed) {
                weaponIndex = Math.Clamp(weaponIndex - 1, 0, weaponIndices.Length - 1);    
                weaponKeys[weaponIndices[weaponIndex]] = true;
            } else if (Input.MenuRight.Check && Input.Jump.Pressed) {
                weaponIndex = Math.Clamp(weaponIndex + 1, 0, weaponIndices.Length - 1);       
                weaponKeys[weaponIndices[weaponIndex]] = true;
            }   

            cmd.Clear();

            var strafe = keyStrafe;
            var speed = keyRun ? 1 : 0;
            var forward = 0;
            var side = 0;

            if (config.game_alwaysrun)
            {
                speed = 1 - speed;
            }

            if (keyTurnLeft || keyTurnRight)
            {
                turnHeld++;
            }
            else
            {
                turnHeld = 0;
            }

            int turnSpeed;
            if (turnHeld < PlayerBehavior.SlowTurnTics)
            {
                turnSpeed = 2;
            }
            else
            {
                turnSpeed = speed;
            }

            if (strafe)
            {
                if (keyTurnRight)
                {
                    side += PlayerBehavior.SideMove[speed];
                }
                if (keyTurnLeft)
                {
                    side -= PlayerBehavior.SideMove[speed];
                }
            }
            else
            {
                if (keyTurnRight)
                {
                    cmd.AngleTurn -= (short)PlayerBehavior.AngleTurn[turnSpeed];
                }
                if (keyTurnLeft)
                {
                    cmd.AngleTurn += (short)PlayerBehavior.AngleTurn[turnSpeed];
                }
            }

            if (keyForward)
            {
                forward += PlayerBehavior.ForwardMove[speed];
            }
            if (keyBackward)
            {
                forward -= PlayerBehavior.ForwardMove[speed];
            }

            if (keyStrafeLeft)
            {
                side -= PlayerBehavior.SideMove[speed];
            }
            if (keyStrafeRight)
            {
                side += PlayerBehavior.SideMove[speed];
            }

            if (keyFire)
            {
                cmd.Buttons |= TicCmdButtons.Attack;
            }

            if (keyUse)
            {
                cmd.Buttons |= TicCmdButtons.Use;
            }

            // Check weapon keys.
            for (var i = 0; i < weaponKeys.Length; i++)
            {
                if (weaponKeys[i])
                {
                    cmd.Buttons |= TicCmdButtons.Change;
                    cmd.Buttons |= (byte)(i << TicCmdButtons.WeaponShift);
                    break;
                }
            }



            if (forward > PlayerBehavior.MaxMove)
            {
                forward = PlayerBehavior.MaxMove;
            }
            else if (forward < -PlayerBehavior.MaxMove)
            {
                forward = -PlayerBehavior.MaxMove;
            }
            if (side > PlayerBehavior.MaxMove)
            {
                side = PlayerBehavior.MaxMove;
            }
            else if (side < -PlayerBehavior.MaxMove)
            {
                side = -PlayerBehavior.MaxMove;
            }

            cmd.ForwardMove += (sbyte)forward;
            cmd.SideMove += (sbyte)side;
        }
    
        public void Reset() {
        }

        public void GrabMouse() {
        }

        public void ReleaseMouse() {
        }

        public void Dispose() {
            
        }
    
        public int MaxMouseSensitivity {
            get
            {
                return 9;
            }
        }

        public int MouseSensitivity {
            get {
                return 3;
            }

            set {
            }
        }
    }
}