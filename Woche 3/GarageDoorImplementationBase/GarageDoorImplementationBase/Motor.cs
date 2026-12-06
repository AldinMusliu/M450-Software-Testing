namespace GarageDoorImplementationBase
{
    public enum DriveState { Off, OnUp, OnDown }
    public class Motor
    {
        public DriveState State { get; set; } = DriveState.Off;
    }
}
