using Lesson02.OOP;

MachineController machine = new("Machine 01");

Console.WriteLine(machine.IsRunning);

machine.Start();

Console.WriteLine(machine.IsRunning);

machine.Stop();

Console.WriteLine(machine.IsRunning);