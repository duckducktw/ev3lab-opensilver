using System.Windows;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public interface ILoaderDefinitionService
{
	ResourceDictionary GetResourceDictionary(string name);

	DefinitionReference TryLoadComponent(QualifiedName target);
}
