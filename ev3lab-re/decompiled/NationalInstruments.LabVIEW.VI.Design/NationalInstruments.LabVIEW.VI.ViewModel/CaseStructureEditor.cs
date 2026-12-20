using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class CaseStructureEditor : StructureEditor, IAsyncTransactionCreator
{
	public bool CanDeleteFrame => ConvertToDefault((bool?)GetProperty((CaseStructure model) => model.NestedDiagrams.Count > 1));

	public bool CanMakeDefault => ConvertToDefault((bool?)GetProperty((CaseStructure model) => model.SelectorType != BuiltinDataType.Boolean && model.SelectedCase != model.DefaultCase));

	public bool CanRemoveDefault => ConvertToDefault((bool?)GetProperty((CaseStructure model) => model.SelectorType != BuiltinDataType.Boolean && model.SelectedCase == model.DefaultCase));

	public CaseStructure CaseStructure => (CaseStructure)Element;

	public bool HasEmptyCases => ConvertToDefault((bool?)GetProperty((CaseStructure model) => model.NestedDiagrams.Count > 1 && model.NestedDiagrams.Any((NestedDiagram d) => !d.Connectables.Any())));

	public CaseStructureEditor(CaseStructure model)
		: base(model)
	{
	}

	public CaseStructureEditor(IEnumerable<CaseStructure> models)
		: base(models.Cast<Structure>())
	{
	}

	public void AddCaseAfter()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add Case Diagram.", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			AddCase(model, model.SelectedIndex + 1);
		});
		activeTransaction.Commit();
	}

	public void AddCaseBefore()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Add Case Diagram.", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			AddCase(model, model.SelectedIndex);
		});
		activeTransaction.Commit();
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseAddCaseAfterCommand, HandleAddCaseAfter));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseAddCaseBeforeCommand, HandleAddCaseBefore));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseDuplicateCaseCommand, HandleDuplicateCase));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseDeleteCaseCommand, HandleDeleteCase, HandleCanDeleteCase));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseMakeDefaultCommand, HandleMakeDefault, HandleCanMakeDefault));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseRemoveDefaultCommand, HandleRemoveDefault, HandleCanRemoveDefault));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.CaseDeleteEmptyCasesCommand, HandleDeleteEmptyCases, HandleCanDeleteEmptyCases));
	}

	public void DeleteEmptyCases()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete empty cases", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			model.DeleteEmptyCases();
		});
		activeTransaction.Commit();
	}

	public void DeleteSelectedCase()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Case Diagram", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			model.SelectedCase.Delete();
		});
		activeTransaction.Commit();
	}

	public void DuplicateSelectedCase()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Duplicate Case Diagram", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			model.SelectedCase = model.SelectedCase.DuplicateCase();
		});
		activeTransaction.Commit();
	}

	public void MakeDefaultCase(CaseDiagram newDefault)
	{
		if (IsMultiViewModel)
		{
			throw new InvalidOperationException("Can't have same diagram be default on multiple case structures.");
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Make Case Default", TransactionPurpose.User);
		CaseStructure.DefaultCase = newDefault;
		activeTransaction.Commit();
	}

	public void MakeSelectedCaseDefault()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Make Case Default", TransactionPurpose.User);
		Execute((CaseStructure model) =>
		{
			model.DefaultCase = model.SelectedCase;
		});
		activeTransaction.Commit();
	}

	public void ViewNextCase()
	{
		Execute((CaseStructure model) =>
		{
			model.SelectedCase = model.NextCase;
		});
	}

	public void ViewPreviousCase()
	{
		Execute((CaseStructure model) =>
		{
			model.SelectedCase = model.PreviousCase;
		});
	}

	protected override void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.ViewElementCollectionChanged(sender, e);
		NotifyPropertyChanged("CanDeleteFrame");
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
	}

	private static void AddCase(CaseStructure model, int index)
	{
		CaseDiagram caseDiagram = new CaseDiagram();
		model.NestedDiagrams.Insert(index, caseDiagram);
		model.SelectedCase = caseDiagram;
	}

	private void EditCasePattern(FrameworkElement source)
	{
		if (!IsMultiViewModel)
		{
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)source);
			if (activeDesigner != null && activeDesigner.TryGetVisualForModel(Element) is CaseStructureControl caseStructureControl)
			{
				((UIElement)caseStructureControl).UpdateLayout();
				caseStructureControl.FocusText();
			}
		}
	}

	private void HandleAddCaseAfter(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessAddCaseAfter((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	internal void ProcessAddCaseAfter(FrameworkElement sender)
	{
		if (IsMultiViewModel)
		{
			AddCaseAfter();
			return;
		}
		TransactionManager.BeginAsyncTransaction("Add Case After", this);
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			AddCase(CaseStructure, CaseStructure.SelectedIndex + 1);
			activeTransaction.Commit();
		}
		EditCasePattern(sender);
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel: false);
		}
	}

	private void HandleAddCaseBefore(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessAddCaseBefore((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	internal void ProcessAddCaseBefore(FrameworkElement sender)
	{
		if (IsMultiViewModel)
		{
			AddCaseBefore();
			return;
		}
		TransactionManager.BeginAsyncTransaction("Add Case Before", this);
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			AddCase(CaseStructure, CaseStructure.SelectedIndex);
			activeTransaction.Commit();
		}
		EditCasePattern(sender);
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel: false);
		}
	}

	private void HandleDuplicateCase(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessDuplicateCase((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	internal void ProcessDuplicateCase(FrameworkElement sender)
	{
		if (IsMultiViewModel)
		{
			DuplicateSelectedCase();
			return;
		}
		TransactionManager.BeginAsyncTransaction("Duplicate case", this);
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			CaseStructure.SelectedCase = CaseStructure.SelectedCase.DuplicateCase();
			activeTransaction.Commit();
		}
		EditCasePattern(sender);
		if (TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel: false);
		}
	}

	private void HandleDeleteCase(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteSelectedCase();
	}

	private void HandleCanDeleteCase(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ConvertToDefault(CanDeleteFrame);
	}

	private void HandleRemoveStructure(object sender, ExecutedRoutedEventArgs e)
	{
		RemoveStructure();
	}

	private void HandleNextCaseClick(object sender, RoutedEventArgs e)
	{
		ViewNextCase();
	}

	private void HandlePreviousCaseClick(object sender, RoutedEventArgs e)
	{
		ViewPreviousCase();
	}

	private void HandleMakeDefault(object sender, ExecutedRoutedEventArgs e)
	{
		MakeDefaultCase(CaseStructure.SelectedCase);
	}

	private void HandleCanMakeDefault(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ConvertToDefault(CanMakeDefault);
	}

	private void HandleRemoveDefault(object sender, ExecutedRoutedEventArgs e)
	{
		MakeDefaultCase(null);
	}

	private void HandleCanRemoveDefault(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ConvertToDefault(CanRemoveDefault);
	}

	private void HandleDeleteEmptyCases(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteEmptyCases();
	}

	private void HandleCanDeleteEmptyCases(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ConvertToDefault(HasEmptyCases);
	}

	public void CompleteTransaction(bool cancel)
	{
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		if (newTransaction is TextTool)
		{
			return TransactionTransferPolicy.PassOwnership;
		}
		return TransactionTransferPolicy.CommitCurrent;
	}
}
