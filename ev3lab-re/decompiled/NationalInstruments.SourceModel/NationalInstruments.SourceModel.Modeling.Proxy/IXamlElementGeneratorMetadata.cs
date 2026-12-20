using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IXamlElementGeneratorMetadata
{
	Type GeneratedType { get; }
}
