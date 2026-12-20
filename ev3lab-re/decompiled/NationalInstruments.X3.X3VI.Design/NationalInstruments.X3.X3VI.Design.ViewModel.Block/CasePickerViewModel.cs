using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class CasePickerViewModel : ViewModelBase, IWeakEventListener
{
	public const string ValueDisplayPropertyName = "ValueDisplay";

	public const string CaseSelectorTypePropertyName = "CaseSelectorType";

	public const string IsBooleanTypePropertyName = "IsBooleanType";

	public const string ShowDeleteOneDiagramPropertyName = "ShowDeleteOneDiagram";

	public const string CanDeleteOneDiagramPropertyName = "CanDeleteOneDiagram";

	private string _valueDisplay;

	private X3Type _caseSelectorType;

	private bool _isBooleanType;

	private List<CaseDiagram> _nestedDiagramCache = new List<CaseDiagram>();

	private ObservableCollection<CasePickerItemViewModel> _items = new ObservableCollection<CasePickerItemViewModel>();

	public ConfigurableCaseStructure Model { get; private set; }

	public BlockNodeViewModel PairedViewModel { get; private set; }

	public ConfigurableCaseStructureViewModel CaseViewModel { get; private set; }

	public string ValueDisplay
	{
		get
		{
			return _valueDisplay;
		}
		private set
		{
			if (!(_valueDisplay == value))
			{
				_valueDisplay = value;
				RaisePropertyChanged("ValueDisplay");
			}
		}
	}

	public X3Type CaseSelectorType
	{
		get
		{
			return _caseSelectorType;
		}
		private set
		{
			if (_caseSelectorType != value)
			{
				_caseSelectorType = value;
				IsBooleanType = _caseSelectorType == X3Type.X3Boolean;
				RaisePropertyChanged("CaseSelectorType");
			}
		}
	}

	public bool IsBooleanType
	{
		get
		{
			return _isBooleanType;
		}
		private set
		{
			if (_isBooleanType != value)
			{
				_isBooleanType = value;
				RaisePropertyChanged("IsBooleanType");
				RaisePropertyChanged("ShowDeleteOneDiagram");
			}
		}
	}

	public bool ShowDeleteOneDiagram
	{
		get
		{
			if (IsBooleanType)
			{
				return CanDeleteOneDiagram;
			}
			return true;
		}
	}

	public bool CanDeleteOneDiagram => Model.NestedDiagrams.Count > 2;

	public ObservableCollection<CasePickerItemViewModel> Items => _items;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "TODO")]
	public CasePickerViewModel(ICompositionHost host, ConfigurableCaseStructure s, ConfigurableCaseStructureViewModel caseViewModel)
	{
		Model = s;
		CaseViewModel = caseViewModel;
		PairedViewModel = new BlockNodeViewModel(host.GetExportedValue<MEFPerformanceCache>(), Model.PairedConfigurableMethodCall);
		foreach (NestedDiagram nestedDiagram in s.NestedDiagrams)
		{
			_items.Add(new CasePickerItemViewModel(this, (ConfigurableCaseDiagram)nestedDiagram));
		}
		RefreshAllCasePickerItemViewModelFlatCaseFrameVariants();
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener((INotifyCollectionChanged)Model.NestedDiagrams, this);
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
		PropertyChangedEventManager.AddListener(PairedViewModel, this, string.Empty);
		RefreshCaseSelectorType();
		RefreshValueDisplay();
	}

	private void RefreshAllCasePickerItemViewModelFlatCaseFrameVariants()
	{
		foreach (CasePickerItemViewModel item in Items)
		{
			item.RefreshFlatCaseFrameVariant();
		}
	}

	private void RefreshCaseSelectorType()
	{
		CaseSelectorType = X3DataTypeHelper.GetX3TypeFromDataType(Model.SelectorType);
	}

	private void RefreshValueDisplay()
	{
		BlockTerminalViewModel caseTerminalViewModel = GetCaseTerminalViewModel();
		if (caseTerminalViewModel != null)
		{
			ValueDisplay = caseTerminalViewModel.ValueDisplayPath;
		}
	}

	public void AddDiagram()
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Add diagram", TransactionPurpose.User);
		NestedDiagram nestedDiagram = Model.CreateNestedDiagram();
		Model.Children.Add(nestedDiagram);
		Model.SelectedCase = (CaseDiagram)nestedDiagram;
		activeTransaction.Commit();
	}

	public virtual bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			if (sender == Model.NestedDiagrams)
			{
				NotifyCollectionChangedEventArgs e2 = (NotifyCollectionChangedEventArgs)e;
				if (e2.Action == NotifyCollectionChangedAction.Add)
				{
					X3Log.DebugLog.Assert(e2.NewItems.Count == 1, "Warning: col.NewItems.Count != 1");
					_items.Insert(e2.NewStartingIndex, new CasePickerItemViewModel(this, (ConfigurableCaseDiagram)e2.NewItems[0]));
				}
				if (e2.Action == NotifyCollectionChangedAction.Remove)
				{
					X3Log.DebugLog.Assert(e2.OldItems.Count == 1, "Warning: col.OldItems.Count != 1");
					_items.RemoveAt(e2.OldStartingIndex);
				}
				if (e2.Action == NotifyCollectionChangedAction.Replace)
				{
					X3Log.DebugLog.Assert(e2.OldItems.Count == e2.NewItems.Count && e2.NewItems.Count == 1, "Warning: col.OldItems.Count != col.NewItems.Count && col.NewItems.Count == 1");
					X3Log.DebugLog.Assert(e2.NewStartingIndex == e2.OldStartingIndex, "Warning: col.NewStartingIndex != col.OldStartingIndex");
					_items[e2.NewStartingIndex] = new CasePickerItemViewModel(this, (ConfigurableCaseDiagram)e2.NewItems[0]);
				}
				if (e2.Action == NotifyCollectionChangedAction.Reset)
				{
					_items.Clear();
					foreach (NestedDiagram nestedDiagram in Model.NestedDiagrams)
					{
						_items.Add(new CasePickerItemViewModel(this, (ConfigurableCaseDiagram)nestedDiagram));
					}
				}
				RefreshAllCasePickerItemViewModelFlatCaseFrameVariants();
				RaisePropertyChanged("CanDeleteOneDiagram");
				RaisePropertyChanged("ShowDeleteOneDiagram");
			}
		}
		else if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == Model)
			{
				if (propertyName == "SelectorType")
				{
					RefreshCaseSelectorType();
				}
			}
			else if (sender == PairedViewModel && propertyName == "Terminals")
			{
				RefreshValueDisplay();
			}
		}
		return true;
	}

	internal BlockTerminalViewModel GetCaseTerminalViewModel()
	{
		return PairedViewModel.Terminals.Where((BlockTerminalViewModel t) => t.IsViewModelFor(Model.PairedConfigurableMethodCall.CaseTerminal)).FirstOrDefault();
	}
}
