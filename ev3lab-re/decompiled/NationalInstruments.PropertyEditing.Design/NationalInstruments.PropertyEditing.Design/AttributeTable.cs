using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.PropertyEditing.Design;

public class AttributeTable
{
	private Dictionary<string, List<Attribute>> _attributes = new Dictionary<string, List<Attribute>>();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "attributetype", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "don'twanttouseNULLtosaythatwedon'thaveany")]
	public bool GetCustomAttributes(string memberName, Type attributetype, out Attribute[] attributes)
	{
		attributes = null;
		if (_attributes.TryGetValue(memberName, out var value))
		{
			attributes = value.Where((Attribute attribute) => attributetype.IsAssignableFrom(attribute.GetType())).ToArray();
			return attributes.Length != 0;
		}
		return false;
	}

	public void AddAttributes(string memberName, IEnumerable<Attribute> attributes)
	{
		_attributes[memberName] = new List<Attribute>(attributes);
	}
}
