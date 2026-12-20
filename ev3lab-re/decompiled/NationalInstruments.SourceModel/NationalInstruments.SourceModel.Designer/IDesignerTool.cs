using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

public interface IDesignerTool
{
	bool IsEditTool { get; }

	bool IsModalTool { get; }

	FrameworkElement Child { get; set; }

	bool UseCustomEventRouting { get; }

	void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate);

	void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool);

	void CancelPendingOperations();
}
