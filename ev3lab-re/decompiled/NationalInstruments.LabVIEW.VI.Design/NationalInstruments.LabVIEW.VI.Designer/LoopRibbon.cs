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

public partial class LoopRibbon : RibbonTab, IRibbonSelectionChanged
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
				if (_editor != null)
				{
					_editor.AddCommandBindings((UIElement)(object)this);
				}
				((FrameworkElement)this).DataContext = _editor;
			}
		}
	}

	public LoopRibbon()
	{
		InitializeComponent();
		_addShift.Command = VIDiagramNodeCommands.LoopAddShiftRegisterCommand;
		_stopIfTrue.Command = VIDiagramNodeCommands.LoopStopIfTrueCommand;
		_continueIfTrue.Command = VIDiagramNodeCommands.LoopContinueIfTrueCommand;
		_replaceWithFor.Command = VIDiagramNodeCommands.WhileReplaceWithForLoopCommand;
		_replaceWithWhile.Command = VIDiagramNodeCommands.ForReplaceWithWhileLoopCommand;
		_autoGrow.Command = VIDiagramNodeCommands.StructureAutoGrowCommand;
		_removeStructure.Command = VIDiagramNodeCommands.StructureRemoveStructureCommand;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Invalid comparison between Unknown and I4
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		IEnumerable<Loop> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<Loop>();
		if (enumerable.Any())
		{
			if (enumerable.All((Loop m) => m is WhileLoop))
			{
				Editor = new WhileLoopEditor(enumerable.Cast<WhileLoop>());
			}
			else if (enumerable.All((Loop m) => m is ForLoop))
			{
				Editor = new ForLoopEditor(enumerable.Cast<ForLoop>());
			}
			else
			{
				Editor = new LoopEditor(enumerable);
			}
			((UIElement)_conditionGroup).Visibility = (enumerable.Any((Loop m) => m.Condition == null) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)_replaceWithFor).Visibility = (!enumerable.All((Loop m) => m is WhileLoop) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)_replaceWithWhile).Visibility = (!enumerable.All((Loop m) => m is ForLoop) ? Visibility.Collapsed : Visibility.Visible);
			bool flag = (int)((UIElement)_replaceWithFor).Visibility != 1 || (int)((UIElement)_replaceWithWhile).Visibility != 1;
			((UIElement)_replaceGroup).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public void Detach()
	{
		((UIElement)(object)this).GetCommandBindings().Clear();
		Editor = null;
	}

}
