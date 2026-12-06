namespace GarageDoorImplementationBase.States
{
    public class OpeningStopped : AbstractDoorState
    {
        // entry / MotorAus()
        public OpeningStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand OeffnendGestoppt");
            controller.MotorOff();
        }

        // Taste -> schliessend (Gegenrichtung)
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }
    }
}
