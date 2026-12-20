using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IXamlElementInitializerInfo
{
	Type InitializedType { get; }
}
