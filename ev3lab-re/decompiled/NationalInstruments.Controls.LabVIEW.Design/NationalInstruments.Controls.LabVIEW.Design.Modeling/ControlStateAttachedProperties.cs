using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Windows;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[Export(typeof(IAttachedPropertyProvider))]
public class ControlStateAttachedProperties : IAttachedPropertyProvider
{
	private static readonly Lazy<FieldInfo> _centerX = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("CenterXProperty"));

	private static readonly Lazy<FieldInfo> _centerY = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("CenterYProperty"));

	private static readonly Lazy<FieldInfo> _rotationAngle = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("RotationAngleProperty"));

	private static readonly Lazy<FieldInfo> _scaleX = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("ScaleXProperty"));

	private static readonly Lazy<FieldInfo> _scaleY = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("ScaleYProperty"));

	private static readonly Lazy<FieldInfo> _skewX = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("SkewXProperty"));

	private static readonly Lazy<FieldInfo> _skewY = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("SkewYProperty"));

	private static readonly Lazy<FieldInfo> _translateX = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("TranslateXProperty"));

	private static readonly Lazy<FieldInfo> _translateY = new Lazy<FieldInfo>(() => typeof(ControlStateProperties).GetField("TranslateYProperty"));

	public IEnumerable<FieldInfo> GetAttachedProperties(XamlElement element)
	{
		if (typeof(UIElement).IsAssignableFrom(element.ReflectedType) && !typeof(FrontPanelCanvas).IsAssignableFrom(element.ReflectedType))
		{
			yield return _centerX.Value;
			yield return _centerY.Value;
			yield return _rotationAngle.Value;
			yield return _scaleX.Value;
			yield return _scaleY.Value;
			yield return _skewX.Value;
			yield return _skewY.Value;
			yield return _translateX.Value;
			yield return _translateY.Value;
		}
	}
}
