namespace NationalInstruments.Controls.Internal;

internal struct ZoomPanInfo(double panX, double panY, double zoomX, double zoomY)
{
	public static readonly ZoomPanInfo Identity = new ZoomPanInfo(0.0, 0.0, 1.0, 1.0);

	private double _panX = panX;

	private double _panY = panY;

	private double _zoomX = zoomX;

	private double _zoomY = zoomY;

	public double PanX => _panX;

	public double PanY => _panY;

	public double ZoomX => _zoomX;

	public double ZoomY => _zoomY;

	public bool IsIdentity()
	{
		if (_panX == 0.0 && _panY == 0.0 && _zoomX == 1.0)
		{
			return _zoomY == 1.0;
		}
		return false;
	}
}
