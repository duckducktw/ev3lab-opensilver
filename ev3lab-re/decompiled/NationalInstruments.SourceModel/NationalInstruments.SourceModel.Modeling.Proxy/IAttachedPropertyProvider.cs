using System.Collections.Generic;
using System.Reflection;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IAttachedPropertyProvider
{
	IEnumerable<FieldInfo> GetAttachedProperties(XamlElement element);
}
