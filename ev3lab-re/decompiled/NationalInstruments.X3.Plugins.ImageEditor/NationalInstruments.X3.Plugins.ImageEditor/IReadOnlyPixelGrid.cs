namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface IReadOnlyPixelGrid<T>
{
	T this[int x, int y] { get; }

	int Width { get; }

	int Height { get; }
}
