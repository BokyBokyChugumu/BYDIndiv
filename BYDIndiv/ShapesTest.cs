using NUnit.Framework;

namespace BYDIndiv;

[TestFixture]
public class ShapeTests
{
    
    private readonly IShape sphere = new Sphere(5);
    private readonly IShape cylinder = new Cylinder(3, 7);
    private readonly IShape rectangle = new Rectangle(4, 8);
    private readonly IShape cube = new Cube(4);

    // --- Sphere ---
    [Test]
    public void TestSphereCalculateArea()
    {
        // 4 * PI * 5^2 ≈ 314.159
        Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateVolume()
    {
        // (4/3) * PI * 5^3 ≈ 523.599
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.599).Within(0.001));
    }

    // --- Cylinder ---
    [Test]
    public void TestCylinderCalculateArea()
    {
        // 2 * PI * 3 * (3 + 7) ≈ 188.496
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume()
    {
        // PI * 3^2 * 7 ≈ 197.920
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
    }

    // --- Rectangle ---
    [Test]
    public void TestRectangleCalculateArea()
    {
        // 4 * 8 = 32
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(32));
    }

    [Test]
    public void TestRectangleCalculateVolume()
    {
        
        Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0));
    }

    // --- Cube ---
    [Test]
    public void TestCubeCalculateArea()
    {
        // 6 * 4^2 = 96
        Assert.That(cube.CalculateArea(), Is.EqualTo(96));
    }

    [Test]
    public void TestCubeCalculateVolume()
    {
        // 4^3 = 64
        Assert.That(cube.CalculateVolume(), Is.EqualTo(64));
    }
}