using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_SubtractElement", Type = typeof(ButtonBase))]
[TemplatePart(Name = "PART_CursorDataGrid", Type = typeof(DataGrid))]
[TemplatePart(Name = "PART_AddElement", Type = typeof(ButtonBase))]
public class CursorLegend : Control
{
	private abstract class CollectionHandler
	{
		private class NotifyingCollectionHandler : CollectionHandler
		{
			protected override bool NotificationEnabled => true;

			protected override void Subscribe()
			{
				((INotifyCollectionChanging)Source).CollectionChanging += SourceCollectionChanged;
			}
		}

		private class NotifyCollectionHandler : CollectionHandler
		{
			protected override bool NotificationEnabled => true;

			protected override void Subscribe()
			{
				((INotifyCollectionChanged)Source).CollectionChanged += SourceCollectionChanged;
			}
		}

		private class EnumerableCollectionHandler : CollectionHandler
		{
			protected override bool NotificationEnabled => false;

			protected override void Subscribe()
			{
			}
		}

		public static CollectionHandler NullHandler = new EnumerableCollectionHandler
		{
			Source = Default<object>.EmptyArray
		};

		private bool _subscribed = true;

		protected abstract bool NotificationEnabled { get; }

		protected CursorLegend Parent { get; private set; }

		protected object Source { get; private set; }

		public static CollectionHandler Create(object source, CursorLegend parent)
		{
			CollectionHandler collectionHandler = NullHandler;
			if (source is INotifyCollectionChanging)
			{
				NotifyingCollectionHandler notifyingCollectionHandler = new NotifyingCollectionHandler();
				notifyingCollectionHandler.Source = source;
				notifyingCollectionHandler.Parent = parent;
				collectionHandler = notifyingCollectionHandler;
			}
			else if (source is INotifyCollectionChanged)
			{
				NotifyCollectionHandler notifyCollectionHandler = new NotifyCollectionHandler();
				notifyCollectionHandler.Source = source;
				notifyCollectionHandler.Parent = parent;
				collectionHandler = notifyCollectionHandler;
			}
			else if (source is IEnumerable)
			{
				EnumerableCollectionHandler enumerableCollectionHandler = new EnumerableCollectionHandler();
				enumerableCollectionHandler.Source = source;
				enumerableCollectionHandler.Parent = parent;
				collectionHandler = enumerableCollectionHandler;
			}
			collectionHandler.Subscribe();
			return collectionHandler;
		}

		public void Unsubscribe()
		{
			_subscribed = false;
		}

		public bool CanAddElements()
		{
			if (Source is IList list)
			{
				return !list.IsReadOnly;
			}
			return false;
		}

		public void Add(object item)
		{
			if (Source is IList { IsReadOnly: false } list)
			{
				list.Add(item);
				if (!NotificationEnabled)
				{
					((IList)Parent._filteredCursors).Add(item);
				}
			}
		}

		public void Remove(object item)
		{
			if (Source is IList { IsReadOnly: false } list)
			{
				list.Remove(item);
				if (!NotificationEnabled)
				{
					((IList)Parent._filteredCursors).Remove(item);
				}
			}
		}

		public IEnumerable<Cursor> GetCursors()
		{
			return ((Source as IEnumerable) ?? Default<object>.EmptyArray).OfType<Cursor>();
		}

		protected abstract void Subscribe();

		protected void SourceCollectionChanged(object sender, EventArgs args)
		{
			if (_subscribed)
			{
				Parent.SourceCollectionChanged(GetCursors().ToArray());
			}
		}
	}

	private readonly NotifyingCollection<Cursor> _filteredCursors = new NotifyingCollection<Cursor>();

	private CollectionHandler _collectionHandler = CollectionHandler.NullHandler;

	private GradientBrush _defaultFill;

	private Brush _defaultStroke;

	private readonly ReadOnlyNotifyingCollection<Cursor> _privateBackingFieldForProperty_Cursors;

	public static readonly DependencyProperty CursorsSourceProperty;

	private ButtonBase _privateBackingFieldForProperty_AddElement;

	private ButtonBase _privateBackingFieldForProperty_SubtractElement;

	private DataGrid _privateBackingFieldForProperty_CursorDataGrid;

	public ReadOnlyNotifyingCollection<Cursor> Cursors => _privateBackingFieldForProperty_Cursors;

	public IEnumerable CursorsSource
	{
		get
		{
			return (IEnumerable)((DependencyObject)this).GetValue(CursorsSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CursorsSourceProperty, (object)value);
		}
	}

	private ButtonBase AddElement => _privateBackingFieldForProperty_AddElement;

	private ButtonBase SubtractElement => _privateBackingFieldForProperty_SubtractElement;

	private DataGrid CursorDataGrid => _privateBackingFieldForProperty_CursorDataGrid;

	protected virtual void OnCursorsSourceChanged(object oldSource, object newSource)
	{
		_collectionHandler.Unsubscribe();
		_collectionHandler = CollectionHandler.Create(newSource, this);
		bool isEnabled = _collectionHandler.CanAddElements();
		AddElement.IfNotNull((ButtonBase b) =>
		{
			((Control)b).IsEnabled = isEnabled;
		});
		SubtractElement.IfNotNull((ButtonBase b) =>
		{
			((Control)b).IsEnabled = isEnabled;
		});
		_filteredCursors.ReplaceAll(_collectionHandler.GetCursors());
	}

	private void SourceCollectionChanged(IList<Cursor> sourceCursors)
	{
		for (int i = 0; i < _filteredCursors.Count; i++)
		{
			if (i == sourceCursors.Count || !object.ReferenceEquals(sourceCursors[i], _filteredCursors[i]))
			{
				_filteredCursors.ReplaceRange(i, _filteredCursors.Count - i, sourceCursors.Skip(i));
				break;
			}
		}
		if (_filteredCursors.Count < sourceCursors.Count)
		{
			_filteredCursors.AddRange(sourceCursors.Skip(_filteredCursors.Count));
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeAddElement(ButtonBase oldAddElement, ButtonBase newAddElement)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		oldAddElement.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click -= AddButton_Click;
		});
		if (newAddElement != null)
		{
			newAddElement.Click += AddButton_Click;
			((Control)newAddElement).IsEnabled = _collectionHandler.CanAddElements();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeSubtractElement(ButtonBase oldSubtractElement, ButtonBase newSubtractElement)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		oldSubtractElement.IfNotNull((ButtonBase b) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			b.Click -= SubtractButton_Click;
		});
		if (newSubtractElement != null)
		{
			newSubtractElement.Click += SubtractButton_Click;
			((Control)newSubtractElement).IsEnabled = _collectionHandler.CanAddElements();
		}
	}

	private void SubtractButton_Click(object sender, RoutedEventArgs e)
	{
		if (CursorDataGrid != null && CursorDataGrid.SelectedItems != null)
		{
			object[] array = CursorDataGrid.SelectedItems.Cast<object>().ToArray();
			foreach (object item in array)
			{
				_collectionHandler.Remove(item);
			}
		}
	}

	private void AddButton_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = new Cursor();
		cursor.SnapToData = false;
		cursor.TargetBrush = (Brush)(object)_defaultFill;
		cursor.CrosshairBrush = _defaultStroke;
		Cursor cursor2 = cursor;
		string[] currentCursorNames = Cursors.Select((Cursor cursor3) => cursor3.Label as string).WhereNotNull().ToArray();
		cursor2.Label = (from i in Enumerable.Range(Cursors.Count + 1, int.MaxValue - Cursors.Count)
			select string.Format(CultureInfo.CurrentCulture, "Cursor {0}", new object[1] { i }) into name
			where !Enumerable.Contains(currentCursorNames, name)
			select name).First();
		_collectionHandler.Add(cursor2);
	}

	private void InitializeInstance()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		_defaultFill = (GradientBrush)new RadialGradientBrush();
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = Colors.Yellow;
		val2.Offset = 0.0;
		GradientStop val3 = new GradientStop();
		val3.Color = Colors.DarkGray;
		val3.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val3);
		_defaultFill.GradientStops = val;
		_defaultStroke = (Brush)new SolidColorBrush(Colors.DarkGray);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CursorLegend()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		CursorsSourceProperty = DependencyProperty.Register("CursorsSource", typeof(IEnumerable), typeof(CursorLegend), new PropertyMetadata((object)null, (PropertyChangedCallback)CursorsSourceChangedShim));
	}

	public CursorLegend()
	{
		_privateBackingFieldForProperty_Cursors = new ReadOnlyNotifyingCollection<Cursor>(_filteredCursors);
		base.DefaultStyleKey = typeof(CursorLegend);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ButtonBase addElement = AddElement;
		DependencyObject templateChild = base.GetTemplateChild("PART_AddElement");
		_privateBackingFieldForProperty_AddElement = (ButtonBase)(object)((templateChild is ButtonBase) ? templateChild : null);
		InitializeAddElement(addElement, AddElement);
		ButtonBase subtractElement = SubtractElement;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_SubtractElement");
		_privateBackingFieldForProperty_SubtractElement = (ButtonBase)(object)((templateChild2 is ButtonBase) ? templateChild2 : null);
		InitializeSubtractElement(subtractElement, SubtractElement);
		_ = CursorDataGrid;
		_privateBackingFieldForProperty_CursorDataGrid = base.GetTemplateChild("PART_CursorDataGrid") as DataGrid;
	}

	private static void CursorsSourceChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CursorLegend cursorLegend = (CursorLegend)(object)d;
		e.OldValue.SafeSubpropertyChanged(cursorLegend.CursorsSourceSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(cursorLegend.CursorsSourceSubpropertyChanged_SL, subscribe: true);
		cursorLegend.OnCursorsSourceChanged((IEnumerable)e.OldValue, (IEnumerable)e.NewValue);
	}

	private void CursorsSourceSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IEnumerable cursorsSource = CursorsSource;
		OnCursorsSourceChanged(cursorsSource, cursorsSource);
	}
}
