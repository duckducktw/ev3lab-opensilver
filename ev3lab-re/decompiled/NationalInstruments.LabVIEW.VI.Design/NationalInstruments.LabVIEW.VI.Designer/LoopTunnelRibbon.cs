using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Designer;

public partial class LoopTunnelRibbon : RibbonTab, IRibbonSelectionChanged
{
	private LoopTunnelEditor _editor;




	private LoopTunnelEditor Editor
	{
		get
		{
			return _editor;
		}
		set
		{
			if (_editor != value)
			{
				if (_editor != null)
				{
					((UIElement)(object)this).GetCommandBindings().Clear();
				}
				_editor = value;
				((FrameworkElement)this).DataContext = _editor;
				if (_editor != null)
				{
					_editor.AddCommandBindings((UIElement)(object)this);
				}
			}
		}
	}

	public LoopTunnelRibbon()
	{
		InitializeComponent();
		_index.Command = VIDiagramNodeCommands.LoopTunnelAutoIndex;
		_replaceWithShift.Command = VIDiagramNodeCommands.LoopTunnelReplaceWithShiftRegister;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<LoopTunnel> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<LoopTunnel>();
		Editor = (enumerable.Any() ? new LoopTunnelEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

}
