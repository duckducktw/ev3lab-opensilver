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

public partial class LoopConditionRibbon : RibbonTab, IRibbonSelectionChanged
{
	private LoopEditor _editor;




	private LoopEditor Editor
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

	public LoopConditionRibbon()
	{
		InitializeComponent();
		_stopIfTrue.Command = VIDiagramNodeCommands.LoopStopIfTrueCommand;
		_continueIfTrue.Command = VIDiagramNodeCommands.LoopContinueIfTrueCommand;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<Loop> enumerable = from c in selectedItems.Select((IDesignerItem v) => v.Model).OfType<LoopCondition>()
			select c.Loop;
		Editor = (enumerable.Any() ? new LoopEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

}
