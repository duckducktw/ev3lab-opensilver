using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.Controls;

public partial class RingPopupMenu : UserControl, IDisposable
{
	private sealed class WeakTimerListener
	{
		private readonly WeakReference _pop;

		public WeakTimerListener(RingPopupMenu pop)
		{
			_pop = new WeakReference(pop);
		}

		public void PopupTimer_Elapsed(object state)
		{
			((RingPopupMenu)_pop.Target)?.PopupTimer_Elapsed();
		}
	}

	private FrameworkElement _popupFrom;

	private MouseEventHandler m__childMouseEnter;

	private MouseEventHandler m__childMouseLeave;

	private Timer _popTimer;

	private bool _disposed;





	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "The popup element is owned by the control.")]
	public FrameworkElement PopupFrom
	{
		get
		{
			return _popupFrom;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected Obj, but got Unknown
			if (_popupFrom != null)
			{
				((UIElement)_popupFrom).MouseLeave -= _popupFrom_MouseLeave;
				((UIElement)_popupFrom).MouseLeftButtonUp -= _popupFrom_MouseClick;
			}
			_popupFrom = value;
			if (_popupFrom != null)
			{
				((UIElement)_popupFrom).MouseLeave += _popupFrom_MouseLeave;
				((UIElement)_popupFrom).MouseLeftButtonUp += _popupFrom_MouseClick;
			}
		}
	}

	private event MouseEventHandler _childMouseEnter
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseEventHandler val = this.m__childMouseEnter;
			MouseEventHandler val2;
			do
			{
				val2 = val;
				MouseEventHandler value2 = (MouseEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__childMouseEnter, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseEventHandler val = this.m__childMouseEnter;
			MouseEventHandler val2;
			do
			{
				val2 = val;
				MouseEventHandler value2 = (MouseEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__childMouseEnter, value2, val2);
			}
			while (val != val2);
		}
	}

	private event MouseEventHandler _childMouseLeave
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseEventHandler val = this.m__childMouseLeave;
			MouseEventHandler val2;
			do
			{
				val2 = val;
				MouseEventHandler value2 = (MouseEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__childMouseLeave, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseEventHandler val = this.m__childMouseLeave;
			MouseEventHandler val2;
			do
			{
				val2 = val;
				MouseEventHandler value2 = (MouseEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__childMouseLeave, value2, val2);
			}
			while (val != val2);
		}
	}

	private event EventHandler<RingPopupMenuItemClickEventArgs> _itemClick;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO: -adove")]
	public event MouseEventHandler ChildMouseEnter
	{
		add
		{
			_childMouseEnter += value;
		}
		remove
		{
			_childMouseEnter -= value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO: -adove")]
	public event MouseEventHandler ChildMouseLeave
	{
		add
		{
			_childMouseLeave += value;
		}
		remove
		{
			_childMouseLeave -= value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO: -adove")]
	public event EventHandler<RingPopupMenuItemClickEventArgs> ItemClick
	{
		add
		{
			_itemClick += value;
		}
		remove
		{
			_itemClick -= value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Grid is owned by user control.")]
	public RingPopupMenu()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)_popGrid).MouseEnter += Menu_MouseEnter;
		((UIElement)_popGrid).MouseLeave += Menu_MouseLeave;
		_popTimer = new Timer(new WeakTimerListener(this).PopupTimer_Elapsed, null, -1, -1);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Dispose(disposing: true);
		}
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_popTimer != null)
		{
			_popTimer.Dispose();
			_popTimer = null;
		}
	}

	public void SetMenuItems(IEnumerable<RingPopupMenuItem> items)
	{
		SetMenuItems(items, null);
	}

	protected void SetMenuItems(IEnumerable<RingPopupMenuItem> items, int? parentId)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_pnlRoot).Children).Clear();
		IEnumerable<RingPopupMenuItem> enumerable = items.Where((RingPopupMenuItem p) => p.ParentId == parentId);
		foreach (RingPopupMenuItem item in enumerable)
		{
			CreateMenuItem(item, items);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Created objects are owned by the control.")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "TFS_TODO")]
	protected void CreateMenuItem(RingPopupMenuItem item, IEnumerable<RingPopupMenuItem> items)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		Border val = new Border();
		Color val2 = default;
		val2.R = byte.MaxValue;
		val2.G = byte.MaxValue;
		val2.B = byte.MaxValue;
		val2.A = byte.MaxValue;
		val.Background = (Brush)new SolidColorBrush(val2);
		val.BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0);
		Border val3 = val;
		((UIElement)val3).MouseEnter += Border_MouseEnter;
		((UIElement)val3).MouseLeave += Border_MouseLeave;
		Grid val4 = new Grid();
		((FrameworkElement)val4).VerticalAlignment = (VerticalAlignment)1;
		Grid val5 = (Grid)(object)(val3.Child = (UIElement)(object)val4);
		TextBlock val7 = new TextBlock();
		val7.Text = item.Heading;
		((FrameworkElement)val7).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)val7).VerticalAlignment = (VerticalAlignment)1;
		((FrameworkElement)val7).Margin = new Thickness(10.0, 5.0, 25.0, 0.0);
		TextBlock val8 = val7;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val5).Children).Add((UIElement)(object)val8);
		if (items.Any((RingPopupMenuItem p) => p.ParentId == item.Id))
		{
			TextBlock val9 = new TextBlock();
			val9.Text = "►";
			((FrameworkElement)val9).HorizontalAlignment = (HorizontalAlignment)2;
			((FrameworkElement)val9).VerticalAlignment = (VerticalAlignment)1;
			TextBlock val10 = val9;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val5).Children).Add((UIElement)(object)val10);
			RingPopupMenu ringPopupMenu = new RingPopupMenu();
			ringPopupMenu.PopupFrom = (FrameworkElement)(object)val3;
			((FrameworkElement)ringPopupMenu).HorizontalAlignment = (HorizontalAlignment)2;
			((FrameworkElement)ringPopupMenu).VerticalAlignment = (VerticalAlignment)0;
			RingPopupMenu ringPopupMenu2 = ringPopupMenu;
			ringPopupMenu2.SetMenuItems(items, item.Id);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val5).Children).Add((UIElement)(object)ringPopupMenu2);
			ringPopupMenu2.ChildMouseEnter += Menu_MouseEnter;
			ringPopupMenu2.ChildMouseLeave += Menu_MouseLeave;
			ringPopupMenu2.ItemClick += ChildMenu_ItemClick;
		}
		((FrameworkElement)val3).Tag = item;
		((UIElement)val3).MouseLeftButtonUp += Border_MouseLeftButtonUp;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_pnlRoot).Children).Add((UIElement)(object)val3);
	}

	private void ChildMenu_ItemClick(object sender, RingPopupMenuItemClickEventArgs args)
	{
		if (_itemClick != null && args.Item != null)
		{
			_itemClick(sender, args);
		}
	}

	private void Border_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RingPopupMenuItem ringPopupMenuItem = ((FrameworkElement)(Border)sender).Tag as RingPopupMenuItem;
		if (_itemClick != null && ringPopupMenuItem != null)
		{
			RingPopupMenuItemClickEventArgs e2 = new RingPopupMenuItemClickEventArgs();
			e2.Item = ringPopupMenuItem;
			_itemClick(sender, e2);
		}
	}

	private void Border_MouseLeave(object sender, MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		Border val = (Border)sender;
		Color val2 = default;
		val2.R = byte.MaxValue;
		val2.G = byte.MaxValue;
		val2.B = byte.MaxValue;
		val2.A = byte.MaxValue;
		val.Background = (Brush)new SolidColorBrush(val2);
	}

	private void Border_MouseEnter(object sender, MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		Border val = (Border)sender;
		Color val2 = default;
		val2.R = 229;
		val2.G = 242;
		val2.B = 246;
		val2.A = byte.MaxValue;
		val.Background = (Brush)new SolidColorBrush(val2);
	}

	private void Menu_MouseLeave(object sender, MouseEventArgs e)
	{
		_popTimer.Change(100, -1);
		if (this.m__childMouseLeave != null)
		{
			this.m__childMouseLeave.Invoke(sender, e);
		}
	}

	private void Menu_MouseEnter(object sender, MouseEventArgs e)
	{
		_popMenu.IsOpen = true;
		_popTimer.Change(-1, -1);
		if (this.m__childMouseEnter != null)
		{
			this.m__childMouseEnter.Invoke(sender, e);
		}
	}

	private void PopupTimer_Elapsed()
	{
		((DependencyObject)_popMenu).Dispatcher.BeginInvoke((Action)(() =>
		{
			_popMenu.IsOpen = false;
		}));
	}

	private void _popupFrom_MouseLeave(object sender, MouseEventArgs e)
	{
		_popTimer.Change(100, -1);
	}

	private void _popupFrom_MouseClick(object sender, MouseEventArgs e)
	{
		_popMenu.IsOpen = true;
		_popTimer.Change(-1, -1);
	}

}
