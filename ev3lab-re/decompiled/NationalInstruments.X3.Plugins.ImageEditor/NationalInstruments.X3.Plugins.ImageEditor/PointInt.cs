namespace NationalInstruments.X3.Plugins.ImageEditor;

public struct PointInt
{
	public static readonly PointInt Zero = default;

	public int X { get; set; }

	public int Y { get; set; }

	public PointInt(int x, int y)
	{
		this = default;
		X = x;
		Y = y;
	}
}
