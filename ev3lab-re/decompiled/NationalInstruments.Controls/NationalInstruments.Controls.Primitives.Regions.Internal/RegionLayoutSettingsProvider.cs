using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal static class RegionLayoutSettingsProvider
{
	private class UIElementLayoutSettingsProvider : IRegionLayoutSettingsProvider
	{
		private readonly UIElement _element;

		public bool IsRoot => _element is RegionPanel;

		public virtual double MinWidth => 0.0;

		public virtual double MaxWidth => double.PositiveInfinity;

		public virtual double MinHeight => 0.0;

		public virtual double MaxHeight => double.PositiveInfinity;

		public virtual Thickness Margin
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
		}

		public Thickness Padding
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return RegionPanel.GetPadding(_element);
			}
		}

		public Thickness OcclusionMargin
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return RegionPanel.GetOcclusionMargin(_element);
			}
		}

		public RegionLayoutOptions LayoutOptions => RegionPanel.GetLayoutOptions(_element);

		public double RelativeWidth => RegionPanel.GetRelativeWidth(_element);

		public double RelativeHeight => RegionPanel.GetRelativeHeight(_element);

		public double RelativeHorizontalPosition => RegionPanel.GetRelativeHorizontalPosition(_element);

		public double RelativeVerticalPosition => RegionPanel.GetRelativeVerticalPosition(_element);

		public RelativeAlignment RelativeHorizontalAlignment => RegionPanel.GetRelativeHorizontalAlignment(_element);

		public RelativeAlignment RelativeVerticalAlignment => RegionPanel.GetRelativeVerticalAlignment(_element);

		public RelativeOrientation RelativeOrientation => RegionPanel.GetRelativeOrientation(_element);

		public event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated;

		public UIElementLayoutSettingsProvider(UIElement element)
		{
			_element = element;
		}

		public void Invalidate(RegionLayoutInvalidatedEventArgs e)
		{
			e.GuardParam("e").NotNull();
			Interlocked.CompareExchange(ref Invalidated, null, null)?.Invoke(this, e);
		}
	}

	private sealed class FrameworkElementLayoutSettingsProvider : UIElementLayoutSettingsProvider
	{
		private readonly FrameworkElement _element;

		private readonly DependencyPropertyListener[] _listeners;

		public override double MinWidth => _element.MinWidth;

		public override double MaxWidth => _element.MaxWidth;

		public override double MinHeight => _element.MinHeight;

		public override double MaxHeight => _element.MaxHeight;

		public override Thickness Margin
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return _element.Margin;
			}
		}

		public FrameworkElementLayoutSettingsProvider(FrameworkElement element)
			: base((UIElement)(object)element)
		{
			_element = element;
			_listeners = GetFrameworkElementLayoutPropertyListeners(element, FrameworkElementPropertyChanged);
		}

		private void FrameworkElementPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
		{
			string propertyName = e.PropertyName;
			RegionLayoutSettings settings = (RegionLayoutSettings)Enum.Parse(typeof(RegionLayoutSettings), propertyName, ignoreCase: false);
			RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(settings);
			Invalidate(args);
		}
	}

	private static readonly DependencyProperty SavedProviderProperty;

	private static readonly string[] _frameworkElementLayoutPropertyNames;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionLayoutSettingsProvider()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		_frameworkElementLayoutPropertyNames = new string[5]
		{
			FrameworkElement.MinWidthProperty.GetName(typeof(FrameworkElement)),
			FrameworkElement.MaxWidthProperty.GetName(typeof(FrameworkElement)),
			FrameworkElement.MinHeightProperty.GetName(typeof(FrameworkElement)),
			FrameworkElement.MaxHeightProperty.GetName(typeof(FrameworkElement)),
			FrameworkElement.MarginProperty.GetName(typeof(FrameworkElement))
		};
		SavedProviderProperty = DependencyProperty.RegisterAttached("SavedProvider", typeof(IRegionLayoutSettingsProvider), typeof(RegionLayoutSettingsProvider), new PropertyMetadata((object)null));
	}

	private static IRegionLayoutSettingsProvider GetSavedProvider(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (IRegionLayoutSettingsProvider)((DependencyObject)element).GetValue(SavedProviderProperty);
	}

	private static void SetSavedProvider(UIElement element, IRegionLayoutSettingsProvider value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(SavedProviderProperty, (object)value);
	}

	public static IRegionLayoutSettingsProvider GetProvider(UIElement element)
	{
		return element.GetValueOrDefault<UIElement, IRegionLayoutSettingsProvider>(GetProviderCore);
	}

	public static DependencyPropertyListener[] GetFrameworkElementLayoutPropertyListeners(FrameworkElement element, EventHandler<DependencyPropertyListenerChangedEventArgs> handler)
	{
		DependencyPropertyListener[] array = new DependencyPropertyListener[_frameworkElementLayoutPropertyNames.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string propertyName = _frameworkElementLayoutPropertyNames[i];
			array[i] = new DependencyPropertyListener((DependencyObject)(object)element, propertyName);
			array[i].Changed += handler;
		}
		return array;
	}

	public static bool IsDefinition(IRegionLayoutSettingsProvider layoutSettings)
	{
		if (!(layoutSettings is RegionLayoutDefinition) && !(layoutSettings is GeometryLayoutSettingsProvider))
		{
			return (layoutSettings as UIElementLayoutSettingsProvider).GetValueOrDefault((UIElementLayoutSettingsProvider p) => p.IsRoot);
		}
		return true;
	}

	private static IRegionLayoutSettingsProvider GetProviderCore(UIElement element)
	{
		IRegionLayoutSettingsProvider regionLayoutSettingsProvider = GetSavedProvider(element);
		if (regionLayoutSettingsProvider == null)
		{
			FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
			regionLayoutSettingsProvider = ((val != null) ? new FrameworkElementLayoutSettingsProvider(val) : new UIElementLayoutSettingsProvider(element));
			SetSavedProvider(element, regionLayoutSettingsProvider);
		}
		return regionLayoutSettingsProvider;
	}
}
