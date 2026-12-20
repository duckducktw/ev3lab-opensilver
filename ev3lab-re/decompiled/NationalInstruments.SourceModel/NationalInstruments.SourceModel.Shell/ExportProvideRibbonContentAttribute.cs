using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportProvideRibbonContentAttribute : ExportAttribute
{
	public Type AdornedType { get; private set; }

	public Type ModelType { get; private set; }

	public ExportProvideRibbonContentAttribute(Type modelType)
		: base(typeof(IProvideRibbonContent))
	{
		ModelType = modelType;
		AdornedType = null;
	}

	public ExportProvideRibbonContentAttribute(Type modelType, Type adornedType)
		: base(typeof(IProvideRibbonContent))
	{
		ModelType = modelType;
		AdornedType = adornedType;
	}
}
