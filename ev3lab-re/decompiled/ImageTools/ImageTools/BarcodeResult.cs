using System.Collections.ObjectModel;
using System.Windows;

namespace ImageTools;

public class BarcodeResult
{
	private Collection<Point> _points = new Collection<Point>();

	private Collection<int> _rawBytes = new Collection<int>();

	public Collection<Point> Points => _points;

	public Collection<int> RawBytes => _rawBytes;

	public string Text { get; set; }

	public BarcodeResultFormat Format { get; set; }
}
