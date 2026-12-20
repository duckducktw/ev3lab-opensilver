using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "ringGrid", Type = typeof(Grid))]
[TemplatePart(Name = "PART_PrevRepeatButton", Type = typeof(RepeatButton))]
[TemplatePart(Name = "PART_RingTextBlock", Type = typeof(TextBlock))]
[TemplatePart(Name = "ringPopup", Type = typeof(RingPopupMenu))]
[DefaultProperty("Value")]
[TemplatePart(Name = "PART_NextRepeatButton", Type = typeof(RepeatButton))]
public class RingControlBase<T> : LVSelector<T>
{
	private TextBlock _ringText;

	private RepeatButton _nextRepeatButton;

	private RepeatButton _prevRepeatButton;

	private Grid _ringGrid;

	private RingPopupMenu _ringPopup;

	public RingControlBase()
	{
		Initialize();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are owned by the control.")]
	public override void OnApplyTemplate()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_RingTextBlock");
		_ringText = (TextBlock)(object)((templateChild is TextBlock) ? templateChild : null);
		if (RingNames != null && RingNames.Count > 0 && Index >= 0 && Index < RingNames.Count)
		{
			_ringText.Text = RingNames[Index];
		}
		DependencyObject templateChild2 = base.GetTemplateChild("PART_NextRepeatButton");
		_nextRepeatButton = (RepeatButton)(object)((templateChild2 is RepeatButton) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("PART_PrevRepeatButton");
		_prevRepeatButton = (RepeatButton)(object)((templateChild3 is RepeatButton) ? templateChild3 : null);
		DependencyObject templateChild4 = base.GetTemplateChild("ringGrid");
		_ringGrid = (Grid)(object)((templateChild4 is Grid) ? templateChild4 : null);
		SetupPopupMenu();
		if (RingNames != null)
		{
			CreateMenuFromNames();
		}
		if (_nextRepeatButton != null)
		{
			((ButtonBase)_nextRepeatButton).Click += NextOnClick;
		}
		if (_prevRepeatButton != null)
		{
			((ButtonBase)_prevRepeatButton).Click += PrevOnClick;
		}
		if (_ringGrid != null)
		{
			((UIElement)_ringGrid).MouseLeftButtonUp += RingGrid_MouseLeftButtonUp;
			((UIElement)_ringGrid).MouseEnter += RingGrid_MouseEnter;
			((UIElement)_ringGrid).MouseLeave += RingGrid_MouseLeave;
		}
		((Control)this).IsEnabledChanged += RingControlBase_IsEnabledChanged;
	}

	private void RingControlBase_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", true);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", true);
		}
	}

	private void RingGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "Normal", true);
	}

	private void RingGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "MouseOver", true);
	}

	private void NextOnClick(object sender, RoutedEventArgs args)
	{
		if (RingNames != null && Index < RingNames.Count - 1)
		{
			Index++;
			_ringText.Text = RingNames[Index];
		}
	}

	private void PrevOnClick(object sender, RoutedEventArgs args)
	{
		if (RingNames != null && Index > 0)
		{
			Index--;
			_ringText.Text = RingNames[Index];
		}
	}

	public void UpdateMenu(RingDict dictionary)
	{
		List<string> list = new List<string>();
		if (dictionary != null)
		{
			foreach (string key in dictionary.Keys)
			{
				list.Add(key);
			}
		}
		else if (_ringText != null)
		{
			_ringText.Text = string.Empty;
		}
		RingNames = new ReadOnlyCollection<string>(list);
		Index = ((list.Count <= 0) ? (-1) : 0);
		CreateMenuFromNames();
	}

	protected override void OnIndexSet(int newIndex)
	{
		if (_ringText != null)
		{
			if (newIndex >= 0 && newIndex < RingNames.Count)
			{
				_ringText.Text = RingNames[newIndex];
			}
			else
			{
				_ringText.Text = string.Empty;
			}
		}
	}

	public void Initialize()
	{
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Popup is owned by the control.")]
	private void SetupPopupMenu()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		if (_ringPopup != null)
		{
			_ringPopup.ItemClick -= RingPopup_ItemClick;
			((FrameworkElement)_ringPopup._popGrid).SizeChanged -= PopGrid_SizeChanged;
			_ringPopup.PopupFrom = null;
			_ringPopup.Dispose();
		}
		_ringPopup = base.GetTemplateChild("ringPopup") as RingPopupMenu;
		if (_ringPopup != null)
		{
			_ringPopup.ItemClick += RingPopup_ItemClick;
			((FrameworkElement)_ringPopup._popGrid).SizeChanged += PopGrid_SizeChanged;
			_ringPopup.PopupFrom = (FrameworkElement)(object)_ringGrid;
		}
	}

	private void CreateMenuFromNames()
	{
		if (RingNames == null || _ringPopup == null)
		{
			return;
		}
		int num = 0;
		List<RingPopupMenuItem> list = new List<RingPopupMenuItem>();
		foreach (string ringName in RingNames)
		{
			RingPopupMenuItem ringPopupMenuItem = new RingPopupMenuItem();
			ringPopupMenuItem.Heading = ringName;
			ringPopupMenuItem.ParentId = null;
			ringPopupMenuItem.Id = num++;
			list.Add(ringPopupMenuItem);
		}
		_ringPopup.SetMenuItems(list);
	}

	private void RingPopup_ItemClick(object sender, RingPopupMenuItemClickEventArgs e)
	{
		string heading = e.Item.Heading;
		int num = 0;
		foreach (string ringName in RingNames)
		{
			if (ringName == heading)
			{
				Index = num;
				_ringText.Text = heading;
				break;
			}
			num++;
		}
		_ringPopup._popMenu.IsOpen = false;
	}

	private void PopGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Popup popMenu = _ringPopup._popMenu;
		FrameworkElement val = (FrameworkElement)((FrameworkElement)_ringPopup).Parent;
		Size newSize = e.NewSize;
		_ = newSize.Width;
		Size newSize2 = e.NewSize;
		double height = newSize2.Height;
		double num = height / (double)((RingNames == null || RingNames.Count <= 0) ? 1 : RingNames.Count);
		_ = val.ActualWidth;
		double actualHeight = val.ActualHeight;
		popMenu.HorizontalOffset = 0.0;
		popMenu.VerticalOffset = 0.0 - (double)Index * num + actualHeight / 2.0 - num / 2.0;
	}

	private void RingGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_ringPopup._popMenu.IsOpen = true;
	}
}
