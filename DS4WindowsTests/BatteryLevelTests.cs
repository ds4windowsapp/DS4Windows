using DS4Windows;
using DS4Windows.InputDevices;

namespace DS4WindowsTests
{
    [TestClass]
    public class BatteryLevelTests
    {
        [TestMethod]
        public void DecodeDS4BatteryLevels()
        {
            Assert.AreEqual(5, DS4Device.DecodeDS4Battery(0x00, 65));
            Assert.AreEqual(55, DS4Device.DecodeDS4Battery(0x05, 65));
            Assert.AreEqual(85, DS4Device.DecodeDS4Battery(0x08, 65));
            Assert.AreEqual(95, DS4Device.DecodeDS4Battery(0x09, 65));

            Assert.AreEqual(5, DS4Device.DecodeDS4Battery(0x10, 65));
            Assert.AreEqual(55, DS4Device.DecodeDS4Battery(0x15, 65));
            Assert.AreEqual(85, DS4Device.DecodeDS4Battery(0x18, 65));
            Assert.AreEqual(95, DS4Device.DecodeDS4Battery(0x19, 65));

            Assert.AreEqual(100, DS4Device.DecodeDS4Battery(0x0A, 65));
            Assert.AreEqual(100, DS4Device.DecodeDS4Battery(0x1A, 65));
            Assert.AreEqual(100, DS4Device.DecodeDS4Battery(0x1B, 65));
            Assert.AreEqual(65, DS4Device.DecodeDS4Battery(0x1F, 65));
        }

        [TestMethod]
        public void DecodeDualSenseBatteryLevels()
        {
            Assert.AreEqual(85, DualSenseDevice.DecodeDualSenseBattery(0x08, 65));
            Assert.AreEqual(85, DualSenseDevice.DecodeDualSenseBattery(0x18, 65));
            Assert.AreEqual(100, DualSenseDevice.DecodeDualSenseBattery(0x0A, 65));
            Assert.AreEqual(100, DualSenseDevice.DecodeDualSenseBattery(0x2A, 65));

            Assert.AreEqual(65, DualSenseDevice.DecodeDualSenseBattery(0xA5, 65));
            Assert.AreEqual(65, DualSenseDevice.DecodeDualSenseBattery(0xB5, 65));
            Assert.AreEqual(65, DualSenseDevice.DecodeDualSenseBattery(0xF5, 65));
        }
    }
}
