using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(ITemplateLayoutControlType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "OneThirdTwoThirdColumns")]
public sealed class OneThirdTwoThirdColumnsTemplateLayoutType : TemplateLayoutControlType<BaseTemplateLayout>
{
	private static TemplateGridLayoutData _templateGridLayoutData = new TemplateGridLayoutData(new List<double> { 1.0 }, new List<double> { 227.0, 477.0 }, new List<LayoutCell>
	{
		new LayoutCell(0, 0, 1, 1),
		new LayoutCell(0, 1, 1, 1)
	});

	protected override TemplateGridLayoutData TemplateGridLayoutData => _templateGridLayoutData;
}
