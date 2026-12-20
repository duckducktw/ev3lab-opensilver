using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class ModePickerPopup : UserControl, IPopupControl<BlockDefinition>, INotifyPropertyChanged
{
	public const string ControlValuePropertyName = "ControlValue";

	private List<ModeSelectorCategory> _menuCategories = new List<ModeSelectorCategory>();

	private PopUpSide _defaultPopUpSide;

	private PopUpDirection _defaultPopUpDirection;

	private bool _hideArrows;

	private BlockDefinition _controlValue;




	[Import]
	public IClient Client { get; set; }

	public BlockDefinition ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			_controlValue = value;
			OnPropertyChanged("ControlValue");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ModePickerPopup(ModeSelectorCategory rootCategory, BlockDefinition currentBlockDefinition)
	{
		InitializeComponent();
		ShowMenu(rootCategory);
		SetAllSelected(rootCategory, currentBlockDefinition);
	}

	public ModePickerPopup(ModeSelectorCategory rootCategory, PopUpSide popupSide, PopUpDirection popupDirection, bool hideArrows, BlockDefinition currentBlockDefinition)
	{
		InitializeComponent();
		_defaultPopUpSide = popupSide;
		_defaultPopUpDirection = popupDirection;
		_hideArrows = hideArrows;
		ShowMenu(rootCategory);
		SetAllSelected(rootCategory, currentBlockDefinition);
	}

	private bool SetAllSelected(ModeSelectorCategory category, BlockDefinition currentBlockDefinition)
	{
		if (category == null)
		{
			return false;
		}
		bool result = false;
		foreach (ModeSelectorBlock block in category.Blocks)
		{
			if (block.BlockDefinition == currentBlockDefinition)
			{
				block.Selected = true;
				result = true;
			}
			else
			{
				block.Selected = false;
			}
		}
		foreach (ModeSelectorCategory category2 in category.Categories)
		{
			if (SetAllSelected(category2, currentBlockDefinition))
			{
				category2.Selected = true;
				result = true;
			}
			else
			{
				category2.Selected = false;
			}
		}
		return result;
	}

	private void ModePickerMenu_ChangeBlock(object sender, BlockDefinitionEventArgs e)
	{
		ControlValue = e.BlockDefinition;
		PopupControlHelpers.ClosePopup((UserControl)(object)this);
	}

	private void ModePickerMenu_ShowMenuOuterMostMenu(object sender, PolyGroupCategoryEventArgs e)
	{
		ShowMenu(e.Category);
	}

	private void ModePickerMenu_ShowMenuInnerMenu(object sender, PolyGroupCategoryEventArgs e)
	{
		ModePickerMenu modePickerMenu = (ModePickerMenu)sender;
		int num = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children).Count - 1;
		while (num > 0 && (object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children)[num] != modePickerMenu)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children).RemoveAt(num);
			_menuCategories.RemoveAt(num);
			num--;
		}
		ShowMenu(e.Category);
	}

	private void ShowMenu(ModeSelectorCategory category)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		if (category == null)
		{
			return;
		}
		double left = 0.0;
		double top = 0.0;
		double previousMenuWidth = 0.0;
		PopUpSide popUpSide = _defaultPopUpSide;
		PopUpDirection popUpDirection = _defaultPopUpDirection;
		if (_menuCategories.Count > 0)
		{
			X3Log.DebugLog.Assert(((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children).Count == _menuCategories.Count, "Warning: MenuAddingGrid.Children.Count != _menuCategories.Count");
			ModePickerMenu modePickerMenu = (ModePickerMenu)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children)[_menuCategories.Count - 1];
			left = (double)((DependencyObject)modePickerMenu).GetValue(Canvas.LeftProperty);
			top = (double)((DependencyObject)modePickerMenu).GetValue(Canvas.TopProperty);
			ListBoxItem val = (ListBoxItem)((ItemsControl)modePickerMenu._listBox).ItemContainerGenerator.ContainerFromItem((object)category);
			int num = 0;
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)modePickerMenu._listBox).Items).Count; i++)
			{
				if (category == ((PresentationFrameworkCollection<object>)(object)((ItemsControl)modePickerMenu._listBox).Items)[i])
				{
					num = i;
					break;
				}
			}
			top += ((FrameworkElement)val).ActualHeight * (double)num;
			previousMenuWidth = ((FrameworkElement)modePickerMenu._listBox).ActualWidth;
			popUpSide = modePickerMenu.PopUpSide;
			popUpDirection = modePickerMenu.PopUpDirection;
		}
		foreach (ModePickerMenu item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children)
		{
			item.ShowMenu -= ModePickerMenu_ShowMenuOuterMostMenu;
			item.ShowMenu -= ModePickerMenu_ShowMenuInnerMenu;
			item.ShowMenu += ModePickerMenu_ShowMenuInnerMenu;
		}
		_menuCategories.Add(category);
		ModePickerMenu modePickerMenu3 = new ModePickerMenu(category, this, left, previousMenuWidth, top, popUpSide, popUpDirection, _hideArrows);
		modePickerMenu3.ShowMenu += ModePickerMenu_ShowMenuOuterMostMenu;
		modePickerMenu3.ChangeBlock += ModePickerMenu_ChangeBlock;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)MenuCanvas).Children).Add((UIElement)(object)modePickerMenu3);
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
