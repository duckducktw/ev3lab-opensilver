using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public static class DesignerItemExtensions
{
	public static bool IsISelectableSlave(this DesignerItem designerItem)
	{
		return designerItem.GetISelectableMaster() != null;
	}

	public static DesignerItem GetISelectableMaster(this DesignerItem designerItem)
	{
		if (designerItem.Model is ISelectableSlaveElement selectableSlaveElement)
		{
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)designerItem.View);
			return new DesignerItem(selectableSlaveElement.SelectableMasterElement, activeDesigner);
		}
		return null;
	}
}
