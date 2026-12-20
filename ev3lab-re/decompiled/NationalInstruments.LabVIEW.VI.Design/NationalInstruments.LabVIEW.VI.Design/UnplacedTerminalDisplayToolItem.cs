using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class UnplacedTerminalDisplayToolItem : UserControl
{
	private TerminalDisplayTool _terminalPanel;

	private bool _loaded;




	private DataItem DataItem => ((FrameworkElement)this).DataContext as DataItem;

	private TerminalDisplayTool TerminalPanel
	{
		get
		{
			if (_terminalPanel != null)
			{
				return _terminalPanel;
			}
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(DataItem.VirtualInstrument.Host);
			if (activeDesigner != null)
			{
				return activeDesigner.EditPanel as TerminalDisplayTool;
			}
			return null;
		}
	}

	public UnplacedTerminalDisplayToolItem()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)_button).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((FrameworkElement)this).Loaded += HandleLoaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		if (!_loaded)
		{
			UnplacedElementDrawer parentOfType = UIHelpers.GetParentOfType<UnplacedElementDrawer>((DependencyObject)(object)this, null);
			if (parentOfType != null)
			{
				Binding val = new Binding("PinState");
				val.Source = parentOfType;
				val.Converter = (IValueConverter)(object)new PinStateToVisibilityConverter();
				((FrameworkElement)_text).SetBinding(UIElement.VisibilityProperty, val);
				_loaded = true;
			}
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_button.IsSelected = true;
		TerminalDisplayTool terminalPanel = TerminalPanel;
		if (terminalPanel != null)
		{
			terminalPanel.TerminalPlaced += TerminalPlaced;
			terminalPanel.StartDrag(DataItem, ((MouseEventArgs)e).GetPosition((UIElement)(object)terminalPanel));
		}
	}

	private void TerminalPlaced(object sender, EventArgs e)
	{
		_button.IsSelected = false;
		TerminalDisplayTool terminalPanel = TerminalPanel;
		if (terminalPanel != null)
		{
			terminalPanel.TerminalPlaced -= TerminalPlaced;
		}
	}

}
