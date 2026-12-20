using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.X3.App;

public interface IVILibService
{
	string GetPath(string viLibName, QualifiedName target);
}
