using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class ModePickerMenu : UserControl
{
	private ModeSelectorCategory _category;

	private double _left;

	private double _previousMenuWidth;

	private double _top;

	private ModePickerPopup _parent;

	private object _itemClicked;

	private bool _leftClickMouseDown;



	internal PopUpSide PopUpSide { get; private set; }

	internal PopUpDirection PopUpDirection { get; private set; }

	public Visibility ArrowVisibility
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public AdobeAnalyticsLogger Logger { get; set; }

	public event EventHandler<PolyGroupCategoryEventArgs> ShowMenu;

	public event EventHandler<BlockDefinitionEventArgs> ChangeBlock;

	public ModePickerMenu(ModeSelectorCategory category, ModePickerPopup parent, double left, double previousMenuWidth, double top, PopUpSide popUpSide, PopUpDirection popUpDirection, bool hideArrows)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		InitializeComponent();
		_parent = parent;
		_left = left;
		_previousMenuWidth = previousMenuWidth;
		_top = top;
		PopUpSide = popUpSide;
		PopUpDirection = popUpDirection;
		ArrowVisibility = (hideArrows ? Visibility.Collapsed : Visibility.Visible);
		try
		{
			Logger = ((DependencyObject)(object)parent).GetHost().GetExportedValue<AdobeAnalyticsLogger>();
		}
		catch (Exception ex)
		{
			X3Log.DebugLog.WriteLine("Failed to import AdobeAnalyticsLogger at ModePickerMenu - {0}", ex.Message);
		}
		_category = category;
		((NotLastItemToVisibilityConverter)((FrameworkElement)this).Resources[(object)"NotLastItemToVisibilityConverter"]).Category = category;
		((ItemsControl)_listBox).ItemsSource = new List<object>().Concat(category.Categories).Concat(category.Blocks);
		((FrameworkElement)this).SizeChanged += ModePickerMenu_SizeChanged;
	}

	private void ModePickerMenu_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		RePositionMenu();
		if (CheckMenuBound())
		{
			RePositionMenu();
		}
	}

	private bool CheckMenuBound()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Rect uIElementBounds = UIHelpers.GetUIElementBounds(UIHelpers.RootVisual);
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)this, (FrameworkElement)UIHelpers.RootVisual);
		bool result = false;
		if (visualRect.Top < 0.0)
		{
			PopUpDirection = PopUpDirection.Down;
			result = true;
		}
		else if (visualRect.Left < 0.0)
		{
			PopUpSide = PopUpSide.Right;
			result = true;
		}
		else if (visualRect.Bottom > uIElementBounds.Bottom)
		{
			PopUpDirection = PopUpDirection.Up;
			result = true;
		}
		else if (visualRect.Right > uIElementBounds.Right)
		{
			PopUpSide = PopUpSide.Left;
			result = true;
		}
		return result;
	}

	private void RePositionMenu()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Rect uIElementBounds = UIHelpers.GetUIElementBounds(UIHelpers.RootVisual);
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)_parent, (FrameworkElement)UIHelpers.RootVisual);
		if (PopUpSide == PopUpSide.Right)
		{
			if (visualRect.Left + (_left + _previousMenuWidth - 4.0 + ((FrameworkElement)this).ActualWidth) > uIElementBounds.Right)
			{
				((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(uIElementBounds.Width - visualRect.X - ((FrameworkElement)this).ActualWidth));
			}
			else
			{
				((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(_left + _previousMenuWidth - 4.0));
			}
		}
		else if (visualRect.Left + (_left - ((FrameworkElement)this).ActualWidth + 2.0) < 0.0)
		{
			((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(0.0 - visualRect.Left));
		}
		else
		{
			((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(_left - ((FrameworkElement)this).ActualWidth + 2.0));
		}
		if (PopUpDirection == PopUpDirection.Down)
		{
			if (visualRect.Top + (_top + 5.0 + ((FrameworkElement)this).ActualHeight) > uIElementBounds.Height)
			{
				((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(uIElementBounds.Height - visualRect.Y - ((FrameworkElement)this).ActualHeight));
			}
			else
			{
				((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(_top + 5.0));
			}
		}
		else if (visualRect.Top + (_top + 20.0 - ((FrameworkElement)this).ActualHeight) < 0.0)
		{
			((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(0.0 - visualRect.Top));
		}
		else
		{
			((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(_top + 20.0 - ((FrameworkElement)this).ActualHeight));
		}
	}

	private void ListBoxItem_MouseEnter(object sender, MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (_itemClicked == null)
		{
			Rectangle val = (Rectangle)sender;
			ModeSelectorCategory modeSelectorCategory = ((FrameworkElement)val).DataContext as ModeSelectorCategory;
			((Selector)_listBox).SelectedItem = modeSelectorCategory;
			OnShowMenu(modeSelectorCategory);
		}
	}

	private void _listBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			if (e.AddedItems[0] is ModeSelectorCategory)
			{
				OnShowMenu((ModeSelectorCategory)e.AddedItems[0]);
			}
			else
			{
				OnChangeBlock(((ModeSelectorBlock)e.AddedItems[0]).BlockDefinition);
			}
		}
	}

	private void ListBoxItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_leftClickMouseDown = true;
	}

	private void ListBoxItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (_leftClickMouseDown)
		{
			_leftClickMouseDown = false;
			object dataContext = ((FrameworkElement)(Rectangle)sender).DataContext;
			if (_itemClicked == null)
			{
				_itemClicked = dataContext;
			}
			else if (_itemClicked == dataContext)
			{
				_itemClicked = null;
				IEnumerable itemsSource = ((ItemsControl)_listBox).ItemsSource;
				((ItemsControl)_listBox).ItemsSource = null;
				((ItemsControl)_listBox).ItemsSource = itemsSource;
			}
			else
			{
				_itemClicked = dataContext;
			}
		}
	}

	private void OnShowMenu(ModeSelectorCategory category)
	{
		if (ShowMenu != null)
		{
			ShowMenu(this, new PolyGroupCategoryEventArgs(category));
		}
	}

	private void OnChangeBlock(BlockDefinition blockDef)
	{
		if (ChangeBlock != null)
		{
			ChangeBlock(this, new BlockDefinitionEventArgs(blockDef));
		}
	}

}
