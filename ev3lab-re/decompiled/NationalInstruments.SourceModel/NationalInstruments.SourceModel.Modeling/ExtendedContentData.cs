using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ExtendedContentData
{
	private Content _content;

	private Dictionary<string, string> _properties;

	private List<Element> _children;

	public Element Element => _content;

	public Dictionary<string, string> Properties => _properties;

	public List<Element> Children => _children;

	public ExtendedContentData(Content content)
	{
		_content = content;
		_properties = new Dictionary<string, string>();
		_children = new List<Element>();
	}
}
