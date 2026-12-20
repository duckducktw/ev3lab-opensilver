using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Base;

public interface IX3VIDependencyCreator
{
	string CreateNewX3VI(Element forWho, string prefix, bool persistent);

	void DestroyX3VI(Element forWho, string fileName);
}
