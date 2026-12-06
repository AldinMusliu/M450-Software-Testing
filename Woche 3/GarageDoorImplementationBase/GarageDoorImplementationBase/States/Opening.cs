namespace GarageDoorImplementationBase.States
{
    public class Opening : AbstractDoorState
    {
        // entry / MotorAuf()
        public Opening(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Oeffnend");
            controller.MotorOnUp();
        }

        // Taste -> gestoppt oeffnend
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new OpeningStopped(_doorController));
        }

        // Endschalter oben -> offen
        public override void DoorIsUp()
        {
            _doorController.SetCurrentState(new Open(_doorController));
        }
    }
}
