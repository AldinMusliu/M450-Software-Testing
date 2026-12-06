namespace GarageDoorImplementationBase.States
{
    public class Closing : AbstractDoorState
    {
        // entry / MotorAb()
        public Closing(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Schliessend");
            controller.MotorOnDown();
        }

        // Taste -> gestoppt schliessend
        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new ClosingStopped(_doorController));
        }

        // Endschalter unten -> geschlossen
        public override void DoorIsDown()
        {
            _doorController.SetCurrentState(new Closed(_doorController));
        }
    }
}
