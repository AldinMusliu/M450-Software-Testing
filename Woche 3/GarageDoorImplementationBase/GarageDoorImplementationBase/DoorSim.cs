using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoorImplementationBase
{
    internal class DoorSim
    {
        private Motor _motor;
        private DriveState _last_direction = DriveState.Off;
        private float _timeout = 0;

        public float Position { get; set; }

        public int TimePerPercent { get; set; } = 100;

        public int InvocationPeriod { get; set; } = 200;

        public DoorSim(Motor motor)
        {
            _motor = motor;
        }

        public void Reset()
        {
            Position = 0f;
        }

        public void Move()
        {
            if (_last_direction != _motor.State)
            {
                _last_direction = _motor.State;
                _timeout = 0;
            }
            else if (_motor.State != DriveState.Off)
            {
                _timeout += InvocationPeriod;
            }

            while (_timeout > TimePerPercent)
            {
                switch (_motor.State)
                {
                    case DriveState.OnDown:
                        Position += 0.01f;
                        break;

                    case DriveState.OnUp:
                        Position -= 0.01f;
                        break;

                    case DriveState.Off:
                        break;
                }

                _timeout -= TimePerPercent;
            }
        }
    }
}
