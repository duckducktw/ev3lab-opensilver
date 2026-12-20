using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class BuildArrayEditor : ElementBoundsViewModel
{
	public BuildArray BuildArray => Element as BuildArray;

	public bool ConcatenateInputs
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((BuildArray model) => model.ConcatenateInputs));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Update ConcatenateInputs", TransactionPurpose.User);
			Execute((BuildArray model) =>
			{
				model.ConcatenateInputs = value;
			});
			activeTransaction.Commit();
		}
	}

	public BuildArrayEditor(BuildArray model)
		: base(model)
	{
	}

	public BuildArrayEditor(IEnumerable<BuildArray> models)
		: base(models.Cast<Element>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.BuildArraySetBuildArrayCommand, OnSetBuildArray, OnCanSetBuildArray));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.BuildArraySetConcatenateInputsCommand, OnSetConcatenateInputs, OnCanSetConcatenateInputs));
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "ConcatenateInputs")
		{
			NotifyPropertyChanged(propertyName);
		}
	}

	private void OnSetBuildArray(object sender, ExecutedRoutedEventArgs e)
	{
		ConcatenateInputs = false;
	}

	private void OnCanSetBuildArray(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = !BuildArray.ConcatenateInputs;
		}
		e.CanExecute = true;
	}

	private void OnSetConcatenateInputs(object sender, ExecutedRoutedEventArgs e)
	{
		ConcatenateInputs = true;
	}

	private void OnCanSetConcatenateInputs(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = BuildArray.ConcatenateInputs;
		}
		e.CanExecute = true;
	}
}
