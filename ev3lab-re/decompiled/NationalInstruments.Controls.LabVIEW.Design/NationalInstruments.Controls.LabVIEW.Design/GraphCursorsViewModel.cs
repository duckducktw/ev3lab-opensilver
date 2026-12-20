using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class GraphCursorsViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private GraphModelElement _graphModel;

	private ListModelElement _cursorsModel;

	private CursorViewModelCollection _cursorsVM;

	private static readonly PropertyIdentifier _cursorsPropertyIdentifier = new PropertyIdentifier("Children");

	private static readonly PropertyIdentifier _labelPropertyIdentifier = new PropertyIdentifier("Label");

	private SimpleCommand _addCursorCommand;

	private SimpleCommand _deleteCommand;

	public ICommand AddCursorCommand
	{
		get
		{
			if (_addCursorCommand == null)
			{
				_addCursorCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					AddNewCursor();
				});
			}
			return _addCursorCommand;
		}
	}

	public new ICommand DeleteCommand
	{
		get
		{
			if (_deleteCommand == null)
			{
				_deleteCommand = new SimpleCommand((object c) => Collection.Count > 0, (object c) =>
				{
					RemoveCursor();
				});
			}
			return _deleteCommand;
		}
	}

	public GraphCursorsViewModel(GraphModelElement element)
		: base(element, _cursorsPropertyIdentifier)
	{
		_graphModel = element;
		_cursorsModel = _graphModel.GetReferenceProperty(_cursorsPropertyIdentifier, createIfNotExists: true) as ListModelElement;
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(_cursorsModel, this);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_cursorsModel, this);
		PropertyChangedEventManager.AddListener(_graphModel, this, "Children");
		PropertyChangedEventManager.AddListener(_graphModel, this, "SelectedCursor");
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		_cursorsVM = new CursorViewModelCollection(this, source);
		return _cursorsVM;
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_graphModel.SelectedCursor == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _graphModel.SelectedCursor));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem == null)
		{
			_graphModel.SelectedCursor = null;
		}
		else
		{
			_graphModel.SelectedCursor = selectedItem.Model;
		}
		_deleteCommand.InvalidateCanExecute();
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedCursor")
			{
				OnSelectedItemChanged();
			}
			result = true;
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			NotifyCollectionChangedEventArgs e3 = (NotifyCollectionChangedEventArgs)e;
			if (e3.Action == NotifyCollectionChangedAction.Remove)
			{
				_graphModel.SelectedCursor = ((_cursorsModel.Count > 0) ? _cursorsModel[0] : null);
			}
			else if (e3.Action == NotifyCollectionChangedAction.Add && _graphModel.SelectedCursor == null && _cursorsModel.Count == 1)
			{
				_graphModel.SelectedCursor = _cursorsModel[0];
			}
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_graphModel.GetReferenceProperty(_cursorsPropertyIdentifier, createIfNotExists: true);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_graphModel.SelectedCursor = listModelElement[selectedIndex];
		}
	}

	public void AssignUniqueName(XamlElementViewModel cursorModel)
	{
		Graph graph = _graphModel.ProxiedObject as Graph;
		string nameFormat = "Cursor {0}";
		Cursor[] array = graph.Children.OfType<Cursor>().ToArray();
		IEnumerable<Cursor> cursors = ((array != null) ? ((IEnumerable<Cursor>)array) : Enumerable.Empty<Cursor>());
		string value = (from suffix in Enumerable.Range(1, int.MaxValue)
			select string.Format(CultureInfo.CurrentCulture, nameFormat, new object[1] { suffix }) into name
			where !cursors.Any((Cursor cursor) => name.Equals(cursor.Label))
			select name).First();
		cursorModel.Model.SetValueProperty(_labelPropertyIdentifier, value);
	}

	private void AddNewCursor()
	{
		Cursor item = InitializeNewCursor();
		using (IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for adding new cursor", TransactionPurpose.User))
		{
			using (IActiveTransaction activeTransaction2 = _graphModel.TransactionManager.BeginTransaction("Adding cursor", TransactionPurpose.User))
			{
				Collection.Add(item);
				activeTransaction2.Commit();
			}
			int index = Collection.Count - 1;
			using (IActiveTransaction activeTransaction3 = _graphModel.TransactionManager.BeginTransaction("Setting cursor name", TransactionPurpose.User))
			{
				AssignUniqueName(Collection[index] as CursorViewModel);
				activeTransaction3.Commit();
			}
			activeTransaction.Commit();
		}
		_graphModel.SelectedCursor = _cursorsModel[Collection.Count - 1];
		_deleteCommand.InvalidateCanExecute();
	}

	private void RemoveCursor()
	{
		int selectedIndex = SelectedIndex;
		_ = SelectedItem;
		Collection.Remove(SelectedItem);
		SelectedIndex = selectedIndex - 1;
		_deleteCommand.InvalidateCanExecute();
	}

	private Cursor InitializeNewCursor()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Cursor cursor = new Cursor();
		RadialGradientBrush val = new RadialGradientBrush();
		GradientStopCollection val2 = new GradientStopCollection();
		GradientStop val3 = new GradientStop();
		val3.Color = Colors.Yellow;
		val3.Offset = 0.0;
		GradientStop val4 = new GradientStop();
		val4.Color = Colors.DarkGray;
		val4.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val2).Add(val3);
		((PresentationFrameworkCollection<GradientStop>)(object)val2).Add(val4);
		((GradientBrush)val).GradientStops = val2;
		Brush crosshairBrush = (Brush)new SolidColorBrush(Colors.DarkGray);
		cursor.TargetBrush = (Brush)(object)val;
		cursor.CrosshairBrush = crosshairBrush;
		cursor.TargetSize = new Size(10.0, 10.0);
		cursor.CrosshairThickness = 2.0;
		cursor.TargetShape = PointShape.Ellipse;
		LayeredGraph.SetPosition((DependencyObject)(object)cursor, GraphLayerPosition.AbovePlots);
		return cursor;
	}
}
