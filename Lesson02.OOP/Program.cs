using Lesson02.OOP;

ICamera camera = new FileCamera(
    "FILE-01",
    "images/product.png"        
);

InspectionService service = new(camera);

service.Inspect();