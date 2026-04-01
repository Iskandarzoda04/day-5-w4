namespace task;

public class ResizableCircle : Circle, resible 
{
    public ResizableCircle(double radius) : base(radius)
    {
    }

    public void Resize(int percent)
    {
        radius = radius * percent / 100;
    }

    public override string ToString()
    {
        return $"ResizableCircle Circle radius={radius}";
    }
}