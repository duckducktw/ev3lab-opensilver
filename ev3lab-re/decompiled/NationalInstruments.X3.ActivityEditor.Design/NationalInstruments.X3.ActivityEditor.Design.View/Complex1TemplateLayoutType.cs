using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateLayoutControlType))]
[ExportMetadata("UniqueID", "Complex1")]
public sealed class Complex1TemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 1.0, 1.0 }, new List<double> { 352.0, 165.0, 165.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 2, 1),
		new LayoutCell(0, 1, 2, 1),
		new LayoutCell(0, 2, 1, 1),
		new LayoutCell(1, 2, 1, 1)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
