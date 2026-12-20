using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(ITemplateLayoutControlType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Complex3")]
public sealed class Complex3TemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 80.0, 224.0 }, new List<double> { 1.0, 1.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 1, 1),
		new LayoutCell(1, 0, 1, 1),
		new LayoutCell(0, 1, 2, 1)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
