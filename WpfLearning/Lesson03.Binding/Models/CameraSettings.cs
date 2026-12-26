using System.Diagnostics;

namespace Lesson03.Binding.Models;

public class CameraSettings
{
    private string _cameraName = "Camera 01";

    public string CameraName
    {
        get => _cameraName;

        set
        {
            _cameraName = value;

            Debug.WriteLine(
                $"CameraName updated: {value}");
        }
    }

    public string RecipeName { get; set; } = "Part-A";

    public double Threshold { get; set; } = 128;
    
    public int Exposure { get; set; } = 5000;
    
    public bool AutoInspection { get; set; } = true;
}