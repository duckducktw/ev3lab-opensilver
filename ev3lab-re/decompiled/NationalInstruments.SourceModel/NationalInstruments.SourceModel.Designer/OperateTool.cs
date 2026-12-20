using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

public partial class OperateTool : UserControl, IDesignerTool
{


	public bool IsEditTool => false;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => false;

	public OperateTool()
	{
		InitializeComponent();
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
	}

	public void CancelPendingOperations()
	{
	}

}
