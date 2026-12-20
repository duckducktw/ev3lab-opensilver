using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ITemplateLayoutControlType))]
[ExportMetadata("UniqueID", "OneThirdTwoThirdWithRightSplit")]
public sealed class OneThirdTwoThirdWithRightSplitTemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 1.0, 1.0 }, new List<double> { 227.0, 477.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 2, 1),
		new LayoutCell(0, 1, 1, 1),
		new LayoutCell(1, 1, 1, 1)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
