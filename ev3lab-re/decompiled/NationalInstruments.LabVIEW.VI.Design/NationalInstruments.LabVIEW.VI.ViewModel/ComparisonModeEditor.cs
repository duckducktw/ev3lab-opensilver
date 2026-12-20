using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class ComparisonModeEditor : ElementBoundsViewModel
{
	public static readonly RibbonCommand SetCompareElementsCommand = DocumentCommands.CreateRibbonCommand("Compare Elements", typeof(ComparisonModeEditor), "Designer/Resources/BlockDiagram/CompareElements_32x32.png", "Designer/Resources/BlockDiagram/CompareElements_16x16.png");

	public static readonly RibbonCommand SetCompareAggregatesCommand = DocumentCommands.CreateRibbonCommand("Compare Aggregates", typeof(ComparisonModeEditor), "Designer/Resources/BlockDiagram/CompareAggregates_32x32.png", "Designer/Resources/BlockDiagram/CompareAggregates_16x16.png");

	public ComparisonNode ComparisonNode => (ComparisonNode)Element;

	public ComparisonMode? ComparisonMode
	{
		get
		{
			return (ComparisonMode?)GetProperty((ComparisonNode e) => e.ComparisonMode);
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set ComparisonMode", TransactionPurpose.User);
			Execute((ComparisonNode model) =>
			{
				model.ComparisonMode = value.Value;
			});
			activeTransaction.Commit();
		}
	}

	public ComparisonModeEditor(ComparisonNode model)
		: base(model)
	{
	}

	public ComparisonModeEditor(IEnumerable<ComparisonNode> models)
		: base(models.Cast<Element>())
	{
	}

	public new void AddCommandBindings(UIElement element)
	{
		element.GetCommandBindings().Add(new CommandBinding(SetCompareElementsCommand, OnSetCompareElements, OnCanSetCompareElements));
		element.GetCommandBindings().Add(new CommandBinding(SetCompareAggregatesCommand, OnSetCompareAggregates, OnCanSetCompareAggregates));
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "ComparisonMode")
		{
			NotifyPropertyChanged(propertyName);
		}
	}

	private void OnSetCompareElements(object sender, ExecutedRoutedEventArgs e)
	{
		ComparisonMode = NationalInstruments.LabVIEW.VI.SourceModel.ComparisonMode.CompareElements;
	}

	private void OnCanSetCompareElements(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			if (ComparisonMode.HasValue)
			{
				checkableCommandParameter.IsChecked = ComparisonNode.ComparisonMode == NationalInstruments.LabVIEW.VI.SourceModel.ComparisonMode.CompareElements;
			}
			else
			{
				checkableCommandParameter.IsChecked = false;
			}
		}
		e.CanExecute = true;
	}

	private void OnSetCompareAggregates(object sender, ExecutedRoutedEventArgs e)
	{
		ComparisonMode = NationalInstruments.LabVIEW.VI.SourceModel.ComparisonMode.CompareAggregates;
	}

	private void OnCanSetCompareAggregates(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			if (ComparisonMode.HasValue)
			{
				checkableCommandParameter.IsChecked = ComparisonNode.ComparisonMode == NationalInstruments.LabVIEW.VI.SourceModel.ComparisonMode.CompareAggregates;
			}
			else
			{
				checkableCommandParameter.IsChecked = false;
			}
		}
		e.CanExecute = true;
	}
}
