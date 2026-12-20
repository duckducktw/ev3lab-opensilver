using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class FlatSequenceEditor : StructureEditor
{
	private FlatSequenceDiagram _selectedDiagram;

	public FlatSequence FlatSequence => (FlatSequence)Element;

	public FlatSequenceDiagram SelectedDiagram
	{
		get
		{
			return _selectedDiagram;
		}
		set
		{
			if (_selectedDiagram != value)
			{
				_selectedDiagram = value;
				NotifyPropertyChanged("SelectedDiagram");
			}
		}
	}

	public FlatSequenceEditor(FlatSequence model)
		: base(model)
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.FlatAddFrameAfterCommand, OnAddFrameAfter, HandleCanAddFrame));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.FlatAddFrameBeforeCommand, OnAddFrameBefore, HandleCanAddFrame));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.FlatDeleteFrameCommand, OnDeleteFrame, HandleCanDeleteFrame));
	}

	public void DeleteFrame(FlatSequenceDiagram diagram)
	{
		if (FlatSequence.NestedDiagrams.Contains(diagram))
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Flat Sequence Frame", TransactionPurpose.User))
			{
				FlatSequence.DeleteFrame(FlatSequence.NestedDiagrams.IndexOf(diagram));
				activeTransaction.Commit();
			}
		}
	}

	public void AddFrameAfter(FlatSequenceDiagram diagram)
	{
		if (FlatSequence.NestedDiagrams.Contains(diagram))
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add Flat Sequence Frame", TransactionPurpose.User))
			{
				FlatSequence.AddFrameAfter(FlatSequence.NestedDiagrams.IndexOf(diagram));
				activeTransaction.Commit();
			}
		}
	}

	public void AddFrameBefore(FlatSequenceDiagram diagram)
	{
		if (FlatSequence.NestedDiagrams.Contains(diagram))
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add Flat Sequence Frame before", TransactionPurpose.User))
			{
				FlatSequence.AddFrameBefore(FlatSequence.NestedDiagrams.IndexOf(diagram));
				activeTransaction.Commit();
			}
		}
	}

	private void OnAddFrameAfter(object sender, ExecutedRoutedEventArgs e)
	{
		AddFrameAfter(SelectedDiagram);
	}

	private void OnAddFrameBefore(object sender, ExecutedRoutedEventArgs e)
	{
		AddFrameBefore(SelectedDiagram);
	}

	private void OnDeleteFrame(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteFrame(SelectedDiagram);
	}

	private void HandleCanAddFrame(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = SelectedDiagram != null;
	}

	private void HandleCanDeleteFrame(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = SelectedDiagram != null && FlatSequence.NestedDiagrams.Count > 1;
	}
}
