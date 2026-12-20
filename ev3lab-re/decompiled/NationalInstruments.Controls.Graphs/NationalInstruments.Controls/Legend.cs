using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class Legend : Control
{
	private readonly ReadOnlyNotifyingCollection<object> _privateBackingFieldForProperty_Items;

	public static readonly DependencyProperty ItemsSourceProperty;

	public static readonly DependencyProperty GlyphSizeProperty;

	public static readonly DependencyProperty ItemBackgroundProperty;

	private readonly NotifyingCollection<object> _items = new NotifyingCollection<object>();

	private readonly CollectionViewSynchronizer _generatedItemsSynchronizer = new CollectionViewSynchronizer();

	private readonly CompositeCollection _generatedItems = new CompositeCollection();

	public ReadOnlyNotifyingCollection<object> Items => _privateBackingFieldForProperty_Items;

	public object ItemsSource
	{
		get
		{
			return ((DependencyObject)this).GetValue(ItemsSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemsSourceProperty, value);
		}
	}

	public Size GlyphSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(GlyphSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(GlyphSizeProperty, (object)value);
		}
	}

	public Brush ItemBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ItemBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemBackgroundProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Legend()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		GlyphSizeProperty = DependencyProperty.Register("GlyphSize", typeof(Size), typeof(Legend), new PropertyMetadata((object)new Size(20.0, 20.0)));
		ItemBackgroundProperty = DependencyProperty.Register("ItemBackground", typeof(Brush), typeof(Legend), new PropertyMetadata((object)null));
		ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(object), typeof(Legend), new PropertyMetadata((object)null, (PropertyChangedCallback)ItemsSourceChangedShim));
	}

	public Legend()
	{
		_privateBackingFieldForProperty_Items = new ReadOnlyNotifyingCollection<object>(_items);
		base.DefaultStyleKey = typeof(Legend);
		InitializeInstance();
	}

	private static void ItemsSourceChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Legend legend = (Legend)(object)d;
		legend.OnItemsSourceChanged(e.OldValue, e.NewValue);
	}

	private void InitializeInstance()
	{
		_generatedItemsSynchronizer.ItemConverter = Proxy.UnwrapTo<object>;
		_generatedItemsSynchronizer.SourceFactory = _generatedItems;
		_generatedItemsSynchronizer.TargetCollection = _items;
	}

	protected virtual void OnItemsSourceChanged(object oldSource, object newSource)
	{
		_generatedItems.Clear();
		if (newSource is Graph graph)
		{
			_generatedItems.Add(new CollectionContainer
			{
				Collection = graph.AllPlots
			});
			_generatedItems.Add(new CollectionContainer
			{
				Collection = graph.Children
			});
		}
		else if (newSource is IEnumerable collection)
		{
			_generatedItems.Add(new CollectionContainer
			{
				Collection = collection
			});
		}
		else
		{
			_generatedItems.Add(newSource);
		}
	}
}
