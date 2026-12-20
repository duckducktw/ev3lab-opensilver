namespace NationalInstruments.Controls.Primitives;

public interface IGraphChild
{
	void RegisterParent(IGraphBase parent);

	void Initialize();

	void UnregisterParent(IGraphBase parent);
}
