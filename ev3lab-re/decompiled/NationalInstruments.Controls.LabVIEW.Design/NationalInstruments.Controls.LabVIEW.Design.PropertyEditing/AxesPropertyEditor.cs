using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class AxesPropertyEditor : UserControl, IWeakEventListener, IAsyncTransactionCreator
{
	private ListModelElement _axesModel;

	private XamlElement _currentAxisModel;

	private GraphModelElement _graphModel;

	private Graph _graph;

	private EditAxisDialog _dlg;

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	internal AxesPropertyEditorInteractor Interactor;

	public static readonly DependencyProperty AxesProperty = DependencyProperty.Register("Axes", typeof(AxisCollection), typeof(AxesPropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		AxesPropertyEditor axesPropertyEditor = (AxesPropertyEditor)(object)sender;
		axesPropertyEditor.OnAxesChanged();
	})));








	public AxisCollection Axes
	{
		get
		{
			return (AxisCollection)((DependencyObject)this).GetValue(AxesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxesProperty, (object)value);
		}
	}

	public ITransactionManager TransactionManager => _graphModel.TransactionManager;

	public AxesPropertyEditor()
	{
		InitializeComponent();
		Interactor = new AxesPropertyEditorInteractor(this);
	}

	private void OnAxesChanged()
	{
		RefreshAxesListboxes();
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(Axes, this);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Axes, this);
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IList<FrameworkElement> list = (from item in exportedValue.ActiveSelection
			where item.Model is GraphModelElement
			select item.View).ToList();
		int count = list.Count;
		if (count > 1 || Axes == null || count == 0)
		{
			((UIElement)_xAxesListing).Visibility = (Visibility)1;
			((UIElement)_yAxesListing).Visibility = (Visibility)1;
			((UIElement)_addXButton).Visibility = (Visibility)1;
			((UIElement)_addYButton).Visibility = (Visibility)1;
			((UIElement)_mixedMessageXAxes).Visibility = (Visibility)0;
			((UIElement)_mixedMessageYAxes).Visibility = (Visibility)0;
		}
		else if (count == 1)
		{
			((UIElement)_xAxesListing).Visibility = (Visibility)0;
			((UIElement)_yAxesListing).Visibility = (Visibility)0;
			((UIElement)_addXButton).Visibility = (Visibility)0;
			((UIElement)_addYButton).Visibility = (Visibility)0;
			((UIElement)_mixedMessageXAxes).Visibility = (Visibility)1;
			((UIElement)_mixedMessageYAxes).Visibility = (Visibility)1;
			_graphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)list[0]) as GraphModelElement;
			_graph = _graphModel.ProxiedObject as Graph;
		}
		if (_graphModel != null)
		{
			_axesModel = _graphModel.GetReferenceProperty(new PropertyIdentifier("Axes"), createIfNotExists: true) as ListModelElement;
		}
	}

	private void OnAxesCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
	{
		RefreshAxesListboxes();
	}

	private void RefreshAxesListboxes()
	{
		Interactor.RefreshAxesCollections();
		_yAxesListing.ItemsSource = Interactor.YAxes;
		_xAxesListing.ItemsSource = Interactor.XAxes;
	}

	private void OnAddXAxisClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddXAxis();
	}

	private void OnAddYAxisClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddYAxis();
	}

	private void OnEditClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)sender;
		_graphModel.TransactionManager.BeginAsyncTransaction("Configuring axis options", this);
		DoubleAxis axis = ((AxisObject)val.DataContext).Axis;
		int index = _axesModel.IndexOfObject(axis);
		_currentAxisModel = _axesModel[index];
		_graphModel.SelectedAxis = _currentAxisModel;
		_dlg = new EditAxisDialog(_currentAxisModel);
		_dlg.ShowModal((DependencyObject)(object)this, AxesDialogCloseHandler, ((AxisObject)val.DataContext).Axis);
	}

	private void AxesDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dlg.DialogOK)
		{
			CompleteTransaction(cancel: true);
		}
		else
		{
			CompleteTransaction(cancel: false);
		}
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)sender;
		Interactor.DeleteAxis(val.DataContext as AxisObject);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			OnAxesCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}

	public void CompleteTransaction(bool cancel)
	{
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

	[DebuggerNonUserCode]
	static AxesPropertyEditor()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
	}
}
