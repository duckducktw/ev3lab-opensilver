using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "SmallBigSmallRows")]
[Export(typeof(ITemplateLayoutControlType))]
public sealed class SmallBigSmallRowsTemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 52.0, 178.0, 52.0 }, new List<double> { 1.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 1, 1),
		new LayoutCell(1, 0, 1, 1),
		new LayoutCell(2, 0, 1, 1)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
