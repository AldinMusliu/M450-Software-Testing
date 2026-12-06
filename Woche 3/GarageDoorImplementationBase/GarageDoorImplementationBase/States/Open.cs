namespace GarageDoorImplementationBase.States
{
    public class Open : AbstractDoorState
    {
        // entry / MotorAus()
        public Open(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Offen");
            controller.MotorOff();
        }

        // Taste -> schliessend
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }
    }
}
