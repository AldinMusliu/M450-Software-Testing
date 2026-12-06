namespace GarageDoorImplementationBase.States
{
    //Anmerkung:
    //AbstractDoorState nicht als Interface, sondern als abstrakte Klasse implementiert,
    //damit hier Defaultverhalten pro Trigger und Referenz auf Torsteuerung implementiert
    //werden können:
    public abstract class AbstractDoorState : IDoorEventReceiver
    {
        protected DoorController _doorController;

        public virtual void KeyPressed() { }
        public virtual void DoorIsUp() { }
        public virtual void DoorIsDown() { }

        public AbstractDoorState(DoorController doorController)
        {
            _doorController = doorController;
        }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
