namespace GarageDoorImplementationBase.States
{
    public class Closed : AbstractDoorState
    {
        // entry / MotorAus()
        public Closed(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Geschlossen");
            controller.MotorOff();
        }

        // Taste -> oeffnend
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Opening(_doorController));
        }
    }
}
