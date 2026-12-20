using NationalInstruments.Composition;

namespace NationalInstruments.X3.Model;

public interface IIsProjectNameValid
{
	bool IsProjectNameValid(ICompositionHost host);
}
