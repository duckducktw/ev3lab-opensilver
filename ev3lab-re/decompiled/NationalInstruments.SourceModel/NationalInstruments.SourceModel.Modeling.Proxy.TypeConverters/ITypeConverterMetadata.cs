using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

public interface ITypeConverterMetadata
{
	Type ConvertedType { get; }
}
