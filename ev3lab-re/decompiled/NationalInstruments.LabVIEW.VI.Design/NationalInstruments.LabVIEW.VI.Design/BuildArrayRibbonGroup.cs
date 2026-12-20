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

public partial class BuildArrayRibbonGroup : RibbonTab, IRibbonSelectionChanged
{
	private BuildArrayEditor _editor;




	private BuildArrayEditor Editor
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

	public BuildArrayRibbonGroup()
	{
		InitializeComponent();
		_buildArrayButton.Command = VIDiagramNodeCommands.BuildArraySetBuildArrayCommand;
		_concatenateInputsButton.Command = VIDiagramNodeCommands.BuildArraySetConcatenateInputsCommand;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<BuildArray> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<BuildArray>();
		Editor = (enumerable.Any() ? new BuildArrayEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

}
