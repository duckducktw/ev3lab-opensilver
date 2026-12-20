using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

public class DoubleNumericModelElement : ControlModelElement
{
	protected override IEnumerable<XamlElementPropertyInfo> PropertyEnumerator(XamlGeneratingHints hints)
	{
		List<XamlElementPropertyInfo> substitutedInfos = new List<XamlElementPropertyInfo>();
		IEnumerable<PropertyIdentifier> boundProperties = ((VirtualInstrument.GetVirtualInstrument(this) != null) ? (from tuple in this.BoundProperties()
			select tuple.Property) : Enumerable.Empty<PropertyIdentifier>());
		foreach (XamlElementPropertyInfo info in base.PropertyEnumerator(hints))
		{
			if (!boundProperties.Contains(info.PropertyIdentifier) && !(GetPropertyExpression(info.PropertyIdentifier) is BindingExpression) && DoublePreserver.IsPreservedProperty(info.PropertyIdentifier.Name, out var attachedPropertyName))
			{
				info.PropertyXamlUsage = XamlUsage.DesignOnly;
				XamlElementPropertyInfo xamlElementPropertyInfo = new XamlElementPropertyInfo();
				xamlElementPropertyInfo.PropertyIdentifier = new PropertyIdentifier(attachedPropertyName, typeof(DoublePreserver));
				xamlElementPropertyInfo.PropertyXamlUsage = XamlUsage.CompileOnly;
				xamlElementPropertyInfo.Value = DoublePreserver.ToRoundtripString((double)info.Value);
				XamlElementPropertyInfo item = xamlElementPropertyInfo;
				substitutedInfos.Add(item);
			}
			yield return info;
		}
		foreach (XamlElementPropertyInfo item2 in substitutedInfos)
		{
			yield return item2;
		}
	}
}
