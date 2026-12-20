using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportProvideStyleRibbonContentAttribute : ExportAttribute
{
	public Type AdornedType { get; private set; }

	public Type ModelType { get; private set; }

	public ExportProvideStyleRibbonContentAttribute(Type modelType)
		: base(typeof(IProvideStyleRibbonContent))
	{
		ModelType = modelType;
		AdornedType = null;
	}

	public ExportProvideStyleRibbonContentAttribute(Type modelType, Type adornedType)
		: base(typeof(IProvideStyleRibbonContent))
	{
		ModelType = modelType;
		AdornedType = adornedType;
	}
}
