using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Divelements.SandRibbon;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class ListBoxAdorner : UserControl, INotifyPropertyChanged, IWeakEventListener, IAsyncTransactionCreator
{
	private FrameworkElement _adornedElement;

	private bool _addIsEnabled = true;

	private bool _removeIsEnabled = true;

	private bool _moveUpIsEnabled = true;

	private bool _moveDownIsEnabled = true;

	private bool _selectNextIsEnabled = true;

	private bool _selectPrevIsEnabled = true;




	public FrameworkElement AdornedElement
	{
		get
		{
			return _adornedElement;
		}
		set
		{
			_adornedElement = value;
		}
	}

	private ListBoxModelElement Proxy => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_adornedElement) as ListBoxModelElement;

	public bool AddIsEnabled
	{
		get
		{
			return _addIsEnabled;
		}
		private set
		{
			_addIsEnabled = value;
			NotifyPropertyChanged("AddIsEnabled");
		}
	}

	public bool RemoveIsEnabled
	{
		get
		{
			return _removeIsEnabled;
		}
		private set
		{
			_removeIsEnabled = value;
			NotifyPropertyChanged("RemoveIsEnabled");
		}
	}

	public bool MoveUpIsEnabled
	{
		get
		{
			return _moveUpIsEnabled;
		}
		private set
		{
			_moveUpIsEnabled = value;
			NotifyPropertyChanged("MoveUpIsEnabled");
		}
	}

	public bool MoveDownIsEnabled
	{
		get
		{
			return _moveDownIsEnabled;
		}
		private set
		{
			_moveDownIsEnabled = value;
			NotifyPropertyChanged("MoveDownIsEnabled");
		}
	}

	public bool SelectNextIsEnabled
	{
		get
		{
			return _selectNextIsEnabled;
		}
		private set
		{
			_selectNextIsEnabled = value;
			NotifyPropertyChanged("SelectNextIsEnabled");
		}
	}

	public bool SelectPrevIsEnabled
	{
		get
		{
			return _selectPrevIsEnabled;
		}
		private set
		{
			_selectPrevIsEnabled = value;
			NotifyPropertyChanged("SelectPrevIsEnabled");
		}
	}

	public ITransactionManager TransactionManager => Proxy.TransactionManager;

	public event PropertyChangedEventHandler PropertyChanged;

	public void Initialize(FrameworkElement el)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		_adornedElement = el;
		ListBox val = (ListBox)el;
		ItemsSourceChanged();
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count == 0)
		{
			RemoveIsEnabled = false;
		}
		PropertyChangedEventManager.AddListener(Proxy, this, "Bindings");
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Proxy.Children, this);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Bindings")
			{
				ItemsSourceChanged();
			}
			return true;
		}
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			ItemsChanged();
			return true;
		}
		return false;
	}

	internal void OnMoveUp(object sender)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ListBox)_adornedElement).SelectedIndex;
		Proxy.MoveUp(selectedIndex);
		if (selectedIndex > 0)
		{
			((Selector)(ListBox)_adornedElement).SelectedIndex = selectedIndex - 1;
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)_adornedElement).Items).Count > 0)
		{
			((Selector)(ListBox)_adornedElement).SelectedIndex = 0;
		}
	}

	internal void OnMoveDown(object sender)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ListBox)_adornedElement).SelectedIndex;
		Proxy.MoveDown(selectedIndex);
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)_adornedElement).Items).Count;
		if (selectedIndex < count - 1)
		{
			((Selector)(ListBox)_adornedElement).SelectedIndex = selectedIndex + 1;
		}
		else if (count > 0)
		{
			((Selector)(ListBox)_adornedElement).SelectedIndex = count - 1;
		}
	}

	internal void OnAdd(object sender)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		int selItemIndex = ((Selector)(ListBox)_adornedElement).SelectedIndex;
		Proxy.TransactionManager.BeginAsyncTransaction("Add List Item", this);
		if (!Proxy.Add(selItemIndex))
		{
			return;
		}
		FrameworkElement adornedElement = _adornedElement;
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)((adornedElement is ListBox) ? adornedElement : null)).Items).Count > 0)
		{
			((Selector)(ListBox)_adornedElement).SelectedIndex = selItemIndex + 1;
			((DependencyObject)_adornedElement).Dispatcher.BeginInvoke((Action)(() =>
			{
				using IActiveTransaction activeTransaction = Proxy.TransactionManager.BeginTransaction("Select added item", TransactionPurpose.NonUser);
				Proxy.SetValueProperty(new PropertyIdentifier("SelectedIndex"), selItemIndex + 1);
				activeTransaction.Commit();
			}));
			ListBoxItem item = (ListBoxItem)((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items)[selItemIndex + 1];
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				TextTool.GetTextTool((DependencyObject)(object)this).EditText((FrameworkElement)(object)item);
			}));
		}
		RemoveIsEnabled = true;
		MoveUpIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
		MoveDownIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
		SelectNextIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
		SelectPrevIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
	}

	internal void OnRemove(object sender)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ListBox val = (ListBox)_adornedElement;
		int selectedIndex = ((Selector)val).SelectedIndex;
		if (Proxy.Remove(selectedIndex))
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count > 0)
			{
				((Selector)(ListBox)_adornedElement).SelectedIndex = ((selectedIndex <= ((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count - 1) ? selectedIndex : (selectedIndex - 1));
				return;
			}
			RemoveIsEnabled = false;
			MoveUpIsEnabled = false;
			MoveDownIsEnabled = false;
			SelectNextIsEnabled = false;
			SelectPrevIsEnabled = false;
		}
	}

	internal void OnPrev(object sender)
	{
		Proxy.SelectPrev();
	}

	internal void OnNext(object sender)
	{
		Proxy.SelectNext();
	}

	private void NotifyPropertyChanged(string propname)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propname));
	}

	public void ItemsSourceChanged()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!Proxy.IsItemsSourceBound)
		{
			AddIsEnabled = true;
			RemoveIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
			MoveUpIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 1;
			MoveDownIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 1;
			SelectNextIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
			SelectPrevIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
		}
		else
		{
			AddIsEnabled = false;
			RemoveIsEnabled = false;
			MoveUpIsEnabled = false;
			MoveDownIsEnabled = false;
			SelectNextIsEnabled = true;
			SelectPrevIsEnabled = true;
		}
	}

	public void ItemsChanged()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!Proxy.IsItemsSourceBound)
		{
			RemoveIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
			MoveUpIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 1;
			MoveDownIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 1;
			SelectNextIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
			SelectPrevIsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)(ListBox)AdornedElement).Items).Count > 0;
		}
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

	public ListBoxAdorner()
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
	}

	public ListBoxAdorner(FrameworkElement el)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
		Initialize(el);
	}

	public void MoveUp(object sender, ActivateEventArgs e)
	{
		OnMoveUp(sender);
	}

	public void MoveDown(object sender, ActivateEventArgs e)
	{
		OnMoveDown(sender);
	}

	public void Add(object sender, ActivateEventArgs e)
	{
		OnAdd(sender);
	}

	public void Remove(object sender, ActivateEventArgs e)
	{
		OnRemove(sender);
	}

	public void Prev(object sender, ActivateEventArgs e)
	{
		OnPrev(sender);
	}

	public void Next(object sender, ActivateEventArgs e)
	{
		OnNext(sender);
	}

}
