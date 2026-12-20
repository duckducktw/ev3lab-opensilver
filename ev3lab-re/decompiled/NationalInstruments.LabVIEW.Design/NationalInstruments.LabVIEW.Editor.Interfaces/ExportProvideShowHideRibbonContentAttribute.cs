using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ExportProvideShowHideRibbonContentAttribute : ExportAttribute
{
	public Type AdornedType { get; private set; }

	public Type ModelType { get; private set; }

	public ExportProvideShowHideRibbonContentAttribute(Type modelType, Type adornedType)
		: base(typeof(IProvideShowHideRibbonContent))
	{
		ModelType = modelType;
		AdornedType = adornedType;
	}

	public ExportProvideShowHideRibbonContentAttribute(Type modelType)
		: base(typeof(IProvideShowHideRibbonContent))
	{
		ModelType = modelType;
		AdornedType = null;
	}
}
