namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class GraphViewModelWrapper
{
	public GraphAxesViewModel Axes { get; private set; }

	public GraphViewModelWrapper(GraphAxesViewModel axes)
	{
		Axes = axes;
	}
}
