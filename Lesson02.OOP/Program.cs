using Lesson02.OOP;

List<Camera> cameras = new()
{
    new UsbCamera("USB-01"),
    new GigECamera("GIGE-01"),
    new SimulatedCamera("SIM-01")
};

foreach (Camera camera in cameras)
{
    camera.Capture();
}