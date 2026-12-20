using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(ITemplateLayoutControlType))]
[ExportMetadata("UniqueID", "SmallBigSmallRowsWithSplitMiddle")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class SmallBigSmallRowsWithSplitMiddleTemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 52.0, 178.0, 52.0 }, new List<double> { 1.0, 1.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 1, 2),
		new LayoutCell(1, 0, 1, 1),
		new LayoutCell(1, 1, 1, 1),
		new LayoutCell(2, 0, 1, 2)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
