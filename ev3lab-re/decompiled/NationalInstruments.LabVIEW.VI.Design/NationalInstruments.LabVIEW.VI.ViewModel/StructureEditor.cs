using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class StructureEditor : ElementBoundsViewModel
{
	public bool AutoGrow
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((Structure m) => m.AutoGrow));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Auto Grow", TransactionPurpose.User);
			Execute((Structure model) =>
			{
				model.AutoGrow = value;
			});
			activeTransaction.Commit();
		}
	}

	public StructureEditor(Structure element)
		: base(element)
	{
	}

	public StructureEditor(IEnumerable<Structure> elements)
		: base(elements.Cast<Element>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.StructureAutoGrowCommand, HandleAutoGrow, HandleCanAutoGrow));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.StructureRemoveStructureCommand, HandleRemoveStructure));
	}

	public void RemoveStructure()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Remove structure.", TransactionPurpose.User);
		Execute((Structure model) =>
		{
			model.TransferToParentDiagram();
		});
		activeTransaction.Commit();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "AutoGrow")
		{
			NotifyPropertyChanged(propertyName);
		}
	}

	private void HandleCanAutoGrow(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = ConvertToDefault(AutoGrow);
		}
		e.CanExecute = true;
	}

	private void HandleAutoGrow(object sender, ExecutedRoutedEventArgs e)
	{
		AutoGrow = !ConvertToDefault(AutoGrow);
	}

	private void HandleRemoveStructure(object sender, ExecutedRoutedEventArgs e)
	{
		RemoveStructure();
	}
}
