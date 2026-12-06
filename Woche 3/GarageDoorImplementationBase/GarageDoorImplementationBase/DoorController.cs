using GarageDoorImplementationBase.States;

namespace GarageDoorImplementationBase
{
    public class DoorController : IDoorEventReceiver
    {
        public IDoorEventReceiver CurrentDoorState { get; private set; }
        private readonly Motor Motor = new();

        public DriveState AntriebsZustand { get { return Motor.State; } }

        public DoorController(Motor motor)
        {
            Motor = motor;
            CurrentDoorState = new Unknown(this);
        }

        public void SetCurrentState(AbstractDoorState state)
        {
            CurrentDoorState = state;
        }

        public void KeyPressed()
        {
            Console.WriteLine("Taste gedrückt");
            CurrentDoorState.KeyPressed();
        }

        public void DoorIsUp()
        {
            Console.WriteLine("Tor Ist Oben");
            CurrentDoorState.DoorIsUp();
        }

        public void DoorIsDown()
        {
            Console.WriteLine("Tor ist unten");
            CurrentDoorState.DoorIsDown();
        }

        public void MotorOff()
        {
            Motor.State = DriveState.Off;
            Console.WriteLine("-> Motor aus");
        }

        public void MotorOnUp()
        {
            Motor.State = DriveState.OnUp;
            Console.WriteLine("-> Motor Ein Auf");
        }

        public void MotorOnDown()
        {
            Motor.State = DriveState.OnDown;
            Console.WriteLine("-> Motor Ein Ab");
        }
    }
}
