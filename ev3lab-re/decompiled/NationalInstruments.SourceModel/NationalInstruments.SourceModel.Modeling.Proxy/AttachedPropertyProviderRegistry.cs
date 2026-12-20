using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(AttachedPropertyProviderRegistry))]
public class AttachedPropertyProviderRegistry
{
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IAttachedPropertyProvider>> Providers { get; set; }

	public IEnumerable<FieldInfo> GetAttachedProperties(XamlElement element)
	{
		foreach (Lazy<IAttachedPropertyProvider> provider in Providers)
		{
			foreach (FieldInfo attachedProperty in provider.Value.GetAttachedProperties(element))
			{
				yield return attachedProperty;
			}
		}
	}
}
