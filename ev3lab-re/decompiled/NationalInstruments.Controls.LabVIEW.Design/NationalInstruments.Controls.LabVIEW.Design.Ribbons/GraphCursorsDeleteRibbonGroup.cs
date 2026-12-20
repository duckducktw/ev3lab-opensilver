using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphCursorsDeleteRibbonGroup : RibbonGroup, IWeakEventListener
{
	public static readonly DependencyProperty CursorsViewModelProperty = DependencyProperty.Register("CursorsViewModel", typeof(GraphCursorsViewModel), typeof(GraphCursorsDeleteRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphCursorViewModelChanged));




	public GraphCursorsViewModel CursorsViewModel
	{
		get
		{
			return (GraphCursorsViewModel)((DependencyObject)this).GetValue(CursorsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CursorsViewModelProperty, (object)value);
		}
	}

	public GraphCursorsDeleteRibbonGroup(GraphCursorsViewModel graphCursorsVM)
	{
		InitializeComponent();
		CursorsViewModel = graphCursorsVM;
	}

	private static void OnGraphCursorViewModelChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is GraphCursorsDeleteRibbonGroup graphCursorsDeleteRibbonGroup)
		{
			if (e.OldValue is GraphCursorsViewModel sender2)
			{
				PropertyChangedEventManager.RemoveListener(sender2, graphCursorsDeleteRibbonGroup, "SelectedItem");
			}
			if (graphCursorsDeleteRibbonGroup.CursorsViewModel.SelectedItem == null)
			{
				((Control)graphCursorsDeleteRibbonGroup._deleteButton).IsEnabled = false;
			}
			else
			{
				((Control)graphCursorsDeleteRibbonGroup._deleteButton).IsEnabled = true;
			}
			PropertyChangedEventManager.AddListener(graphCursorsDeleteRibbonGroup.CursorsViewModel, graphCursorsDeleteRibbonGroup, "SelectedItem");
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedItem")
			{
				if (CursorsViewModel != null && CursorsViewModel.SelectedItem != null)
				{
					((Control)_deleteButton).IsEnabled = true;
				}
				else
				{
					((Control)_deleteButton).IsEnabled = false;
				}
				result = true;
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	static GraphCursorsDeleteRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
