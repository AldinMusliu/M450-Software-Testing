namespace GarageDoorImplementationBase.States
{
    public class ClosingStopped : AbstractDoorState
    {
        // entry / MotorAus()
        public ClosingStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand SchliessendGestoppt");
            controller.MotorOff();
        }

        // Taste -> oeffnend (Gegenrichtung)
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Opening(_doorController));
        }
    }
}
