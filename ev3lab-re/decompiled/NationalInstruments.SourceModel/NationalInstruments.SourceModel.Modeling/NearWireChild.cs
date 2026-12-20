namespace NationalInstruments.SourceModel.Modeling;

public class NearWireChild
{
	private double _distance;

	private DiagramPoint _point;

	private IWireChild _child;

	public IWireChild Child => _child;

	public DiagramPoint Point => _point;

	public double Distance => _distance;

	public NearWireChild(IWireChild child, DiagramPoint point, double distance)
	{
		_child = child;
		_point = point;
		_distance = distance;
	}
}
