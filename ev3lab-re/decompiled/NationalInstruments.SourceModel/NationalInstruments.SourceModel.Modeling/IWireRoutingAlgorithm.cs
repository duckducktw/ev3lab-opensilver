namespace NationalInstruments.SourceModel.Modeling;

public interface IWireRoutingAlgorithm
{
	void RouteWire();

	void InitializeAlgorithm(IWireAutoRouter router);
}
