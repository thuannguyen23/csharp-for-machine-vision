using System.Text;
using Lesson02.DI.Playground.Demos;

// Cho phép in tiếng Việt trong console Windows.
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("==========================================================");
Console.WriteLine("  DI PLAYGROUND - chạy từ trên xuống để hiểu DI");
Console.WriteLine("==========================================================");
Console.WriteLine();

Step1_TightCoupling.Run();
Console.WriteLine();

Step2_ManualInjection.Run();
Console.WriteLine();

Step3_Container.Run();
Console.WriteLine();

Step4_Lifetimes.Run();
Console.WriteLine();

Console.WriteLine("Xong. Mở README.md để làm bài tập tiếp theo.");
