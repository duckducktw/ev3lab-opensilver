using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class CaseStructureRibbon : RibbonTab, IRibbonSelectionChanged
{
	private CaseStructureEditor _editor;











	private CaseStructureEditor Editor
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

	public CaseStructureRibbon()
	{
		InitializeComponent();
		_addCaseAfterButton.Command = VIDiagramNodeCommands.CaseAddCaseAfterCommand;
		_addCaseBeforeButton.Command = VIDiagramNodeCommands.CaseAddCaseBeforeCommand;
		_duplicateCaseButton.Command = VIDiagramNodeCommands.CaseDuplicateCaseCommand;
		_removeCaseButton.Command = VIDiagramNodeCommands.CaseDeleteCaseCommand;
		_makeDefaultButton.Command = VIDiagramNodeCommands.CaseMakeDefaultCommand;
		_removeDefaultButton.Command = VIDiagramNodeCommands.CaseRemoveDefaultCommand;
		_deleteEmptyCasesButton.Command = VIDiagramNodeCommands.CaseDeleteEmptyCasesCommand;
		_autoGrow.Command = VIDiagramNodeCommands.StructureAutoGrowCommand;
		_removeStructure.Command = VIDiagramNodeCommands.StructureRemoveStructureCommand;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<CaseStructure> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<CaseStructure>();
		Editor = (enumerable.Any() ? new CaseStructureEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

}
