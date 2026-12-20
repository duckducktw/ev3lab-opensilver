using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[Export(typeof(IAttachedPropertyProvider))]
public class CanvasAttachedPropertyProvider : IAttachedPropertyProvider
{
	private static readonly Lazy<FieldInfo> _top = new Lazy<FieldInfo>(() => typeof(Canvas).GetField("TopProperty"));

	private static readonly Lazy<FieldInfo> _left = new Lazy<FieldInfo>(() => typeof(Canvas).GetField("LeftProperty"));

	private static readonly Lazy<FieldInfo> _zIndex = new Lazy<FieldInfo>(() => typeof(Canvas).GetField("ZIndexProperty"));

	public IEnumerable<FieldInfo> GetAttachedProperties(XamlElement element)
	{
		if (element.Parent is XamlElement parent)
		{
			if (typeof(Canvas).IsAssignableFrom(parent.ReflectedType))
			{
				yield return _top.Value;
				yield return _left.Value;
			}
			if (typeof(Panel).IsAssignableFrom(parent.ReflectedType))
			{
				yield return _zIndex.Value;
			}
		}
	}
}
