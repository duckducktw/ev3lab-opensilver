using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IXamlScope
{
	IEnumerable<XamlElement> ScopedElements { get; }

	XamlElement FindName(string name);

	void RegisterName(XamlElement element, string name);

	void UnregisterName(string name);

	void UpdateName(string oldName, string newName);
}
