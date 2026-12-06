using GarageDoorImplementationBase;

namespace GarageDoorTests
{
    [TestClass]
    public class GaragentorTests
    {
        [TestMethod]
        public void TF2_Stoppen_Oeffnen_Oben_Schliessen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            Assert.AreEqual("Unknown", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("Closing", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnDown, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("ClosingStopped", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("Opening", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnUp, motor.State);

            tor.DoorIsUp();
            Assert.AreEqual("Open", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("Closing", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnDown, motor.State);
        }

        [TestMethod]
        public void TF1_Schliessen_Unten_Oeffnen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();

            tor.DoorIsDown();
            Assert.AreEqual("Closed", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("Opening", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnUp, motor.State);
        }

        [TestMethod]
        public void TF3_Oeffnen_Stoppen_Schliessen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.KeyPressed();
            tor.KeyPressed();

            tor.KeyPressed();
            Assert.AreEqual("OpeningStopped", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);

            tor.KeyPressed();
            Assert.AreEqual("Closing", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnDown, motor.State);
        }

        [TestMethod]
        public void Negativ_Geschlossen_EsOben_BleibtGeschlossen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.DoorIsDown();

            tor.DoorIsUp();
            Assert.AreEqual("Closed", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }

        [TestMethod]
        public void Negativ_Unbekannt_Endschalter_BleibtUnbekannt()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);

            tor.DoorIsUp();
            tor.DoorIsDown();
            Assert.AreEqual("Unknown", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }

        [TestMethod]
        public void Negativ_Schliessend_EsOben_BleibtSchliessend()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();

            tor.DoorIsUp();
            Assert.AreEqual("Closing", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnDown, motor.State);
        }

        [TestMethod]
        public void Negativ_Geschlossen_EsUnten_BleibtGeschlossen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.DoorIsDown();

            tor.DoorIsDown();
            Assert.AreEqual("Closed", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }

        [TestMethod]
        public void Negativ_Oeffnend_EsUnten_BleibtOeffnend()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.DoorIsDown();
            tor.KeyPressed();

            tor.DoorIsDown();
            Assert.AreEqual("Opening", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.OnUp, motor.State);
        }

        [TestMethod]
        public void Negativ_Offen_Endschalter_BleibtOffen()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.DoorIsDown();
            tor.KeyPressed();
            tor.DoorIsUp();

            tor.DoorIsUp();
            tor.DoorIsDown();
            Assert.AreEqual("Open", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }

        [TestMethod]
        public void Negativ_OeffnendGestoppt_Endschalter_BleibtGestoppt()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.DoorIsDown();
            tor.KeyPressed();
            tor.KeyPressed();

            tor.DoorIsUp();
            tor.DoorIsDown();
            Assert.AreEqual("OpeningStopped", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }

        [TestMethod]
        public void Negativ_SchliessendGestoppt_Endschalter_BleibtGestoppt()
        {
            var motor = new Motor();
            var tor = new DoorController(motor);
            tor.KeyPressed();
            tor.KeyPressed();

            tor.DoorIsUp();
            tor.DoorIsDown();
            Assert.AreEqual("ClosingStopped", tor.CurrentDoorState.ToString());
            Assert.AreEqual(DriveState.Off, motor.State);
        }
    }
}