using Lesson02.OOP;

ICamera camera = new SimulatedCamera("SIM-01");

camera.Connect();

camera.Capture();

camera.Disconnect();