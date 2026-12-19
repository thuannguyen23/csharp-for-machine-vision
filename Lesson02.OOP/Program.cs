using Lesson02.OOP;

MachineViewModel vm = new();

vm.PropertyChanged += (sender, e) =>
{
    Console.WriteLine($"PropertyChanged: {e.PropertyName}");
};

vm.TotalCount = 100;
vm.OkCount = 95;

Console.WriteLine($"TotalCount: {vm.TotalCount}");
Console.WriteLine($"OkCount: {vm.OkCount}");
Console.WriteLine($"NgCount: {vm.NgCount}");