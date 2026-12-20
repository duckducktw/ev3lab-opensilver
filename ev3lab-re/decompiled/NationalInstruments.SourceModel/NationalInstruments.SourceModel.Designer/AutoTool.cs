using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

public partial class AutoTool : UserControl, IDesignerTool
{
	private List<IDesignerTool> _tools = new List<IDesignerTool>();

	private FrameworkElement _child;

	private IDesignerTool _editPanelParent;



	public IEnumerable<IDesignerTool> Tools
	{
		get
		{
			return _tools;
		}
		set
		{
			_tools.Clear();
			if (value != null)
			{
				_tools.AddRange(value);
				UpdateToolTree();
			}
		}
	}

	public bool IsEditTool => Tools.Any((IDesignerTool t) => t.IsEditTool);

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return _child;
		}
		set
		{
			_child = value;
			UpdateToolTree();
		}
	}

	public bool UseCustomEventRouting { get; set; }

	public AutoTool()
	{
		UseCustomEventRouting = true;
		InitializeComponent();
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		foreach (IDesignerTool tool in Tools)
		{
			tool.Activate(designer, designerPanel, isAggregate: true);
		}
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		foreach (IDesignerTool tool in Tools)
		{
			tool.Deactivate(designer, designerDeactivate, replacementTool);
		}
	}

	public void CancelPendingOperations()
	{
		foreach (IDesignerTool tool in Tools)
		{
			tool.CancelPendingOperations();
		}
	}

	private void UpdateToolTree()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		if (_editPanelParent != null && (_editPanelParent != _tools.LastOrDefault() || _child == null))
		{
			_editPanelParent.Child = null;
		}
		if (!Tools.Any())
		{
			((UserControl)this).Content = (UIElement)(object)_child;
			return;
		}
		IDesignerTool designerTool = _tools.First();
		((UserControl)this).Content = (UIElement)designerTool;
		foreach (IDesignerTool item in Tools.Skip(1))
		{
			designerTool.Child = (FrameworkElement)item;
			designerTool = item;
			Control val = (Control)((item is Control) ? item : null);
			if (val != null)
			{
				val.IsTabStop = ((Control)this).IsTabStop;
			}
		}
		_editPanelParent = Tools.Last();
		_editPanelParent.Child = _child;
	}

}
