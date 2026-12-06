namespace GarageDoorImplementationBase.States
{
    public class Unknown : AbstractDoorState
    {
        // entry / MotorAus()
        public Unknown(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Unbekannt");
            controller.MotorOff();
        }

        // Taste -> schliessend
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }
    }
}
