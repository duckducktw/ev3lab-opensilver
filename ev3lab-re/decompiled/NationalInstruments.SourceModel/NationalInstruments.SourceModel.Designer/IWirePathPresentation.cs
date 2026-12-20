namespace NationalInstruments.SourceModel.Designer;

public interface IWirePathPresentation
{
	double StrokeThickness { get; }

	void UpdateStroke(WirePathPresentationState state);
}
