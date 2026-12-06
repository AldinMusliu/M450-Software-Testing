namespace GarageDoorImplementationBase
{
    public interface IDoorEventReceiver
    {
        void KeyPressed();
        void DoorIsUp();
        void DoorIsDown();
    }
}
