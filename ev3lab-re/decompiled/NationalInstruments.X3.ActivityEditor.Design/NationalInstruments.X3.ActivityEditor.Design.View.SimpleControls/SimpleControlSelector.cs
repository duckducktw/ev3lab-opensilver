using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleControlSelector : UserControl, IPartImportsSatisfiedNotification
{








	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[ImportMany]
	public ObservableCollection<ISimpleControlButtonSelectorsType> CommonSimpleControls { get; set; }

	public List<ISimpleControlButtonSelectorsType> CommonSimpleControlsOrdered { get; set; }

	public List<ISimpleControlButtonSelectorsType> CommonSimpleControlsOrderedMinusBigControls { get; set; }

	public List<ISimpleControlButtonSelectorsType> CommonSimpleControlsOrderedMinusBigControlsAndMore { get; set; }

	[ImportMany]
	public ObservableCollection<ISimpleControlType> SimpleControls { get; set; }

	public SimpleControlSelector()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += SimpleControlSelector_FirstLoaded;
	}

	private void SimpleControlSelector_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SimpleControlSelector_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			if (ConfigTokens.ThirdPartyControls)
			{
				((UIElement)_moreButton).Visibility = (Visibility)0;
			}
			((FrameworkElement)this).LayoutUpdated += SimpleControlSelector_LayoutUpdated;
			LayoutUpdatedCore();
		}
	}

	private void SimpleControlSelector_LayoutUpdated(object sender, EventArgs e)
	{
		LayoutUpdatedCore();
	}

	private void LayoutUpdatedCore()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool removeSuperSmallControls = false;
		double actualHeight = ((FrameworkElement)((FrameworkElement)this).Parent).ActualHeight;
		double actualWidth = ((FrameworkElement)((FrameworkElement)this).Parent).ActualWidth;
		((FrameworkElement)_allControlsLisbox).Width = ((180.0 > actualWidth) ? double.NaN : 180.0);
		var val = _allControlsLisbox;
		double height;
		if (130.0 > actualHeight)
		{
			height = ((50.0 > actualHeight) ? 50.0 : double.NaN);
		}
		else
		{
			height = 130.0;
		}
		((FrameworkElement)val).Height = height;
		if (actualHeight < 130.0)
		{
			flag = true;
		}
		if (actualHeight < 60.0)
		{
			removeSuperSmallControls = true;
		}
		if (actualWidth < 123.0)
		{
			SwapItemsControlTo(viewBox: true);
			((FrameworkElement)_viewbox).Height = Math.Max(actualHeight - 6.0, 0.0);
			((FrameworkElement)_viewbox).Width = Math.Max(actualWidth - 6.0, 0.0);
			((FrameworkElement)_simpleControlsItemsControl).Width = 123.0;
		}
		else if (actualHeight < 82.0)
		{
			if (actualWidth > 328.0)
			{
				if (actualHeight > 41.0)
				{
					SwapItemsControlTo(viewBox: false);
					((FrameworkElement)_simpleControlsItemsControl).Width = (flag ? 246 : 328);
				}
				else
				{
					SwapItemsControlTo(viewBox: true);
					((FrameworkElement)_viewbox).Height = Math.Max(actualHeight - 6.0, 0.0);
					((FrameworkElement)_viewbox).Width = Math.Max(actualWidth - 6.0, 0.0);
					((FrameworkElement)_simpleControlsItemsControl).Width = (flag ? 246 : 328);
				}
			}
			else
			{
				SwapItemsControlTo(viewBox: true);
				((FrameworkElement)_viewbox).Height = Math.Max(actualHeight - 6.0, 0.0);
				((FrameworkElement)_viewbox).Width = Math.Max(actualWidth - 6.0, 0.0);
				((FrameworkElement)_simpleControlsItemsControl).Width = (flag ? 123 : 164);
			}
		}
		else if (actualWidth > 164.0)
		{
			SwapItemsControlTo(viewBox: false);
			((FrameworkElement)_simpleControlsItemsControl).Width = (flag ? 123 : 164);
		}
		else
		{
			SwapItemsControlTo(viewBox: false);
			((FrameworkElement)_simpleControlsItemsControl).Width = 123.0;
		}
		RemoveControlsFromSmallAreas(flag, removeSuperSmallControls);
	}

	private void RemoveControlsFromSmallAreas(bool removeControls, bool removeSuperSmallControls)
	{
		if (removeSuperSmallControls)
		{
			_simpleControlsItemsControl.ItemsSource = CommonSimpleControlsOrderedMinusBigControlsAndMore;
		}
		else if (removeControls)
		{
			_simpleControlsItemsControl.ItemsSource = CommonSimpleControlsOrderedMinusBigControls;
		}
		else
		{
			_simpleControlsItemsControl.ItemsSource = CommonSimpleControlsOrdered;
		}
	}

	private void SwapItemsControlTo(bool viewBox)
	{
		if (viewBox)
		{
			if (_viewbox.Child == null)
			{
				UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_nonViewboxGrid).Children)[0];
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_nonViewboxGrid).Children).Remove(val);
				_viewbox.Child = val;
			}
		}
		else if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_nonViewboxGrid).Children).Count == 0)
		{
			UIElement child = _viewbox.Child;
			_viewbox.Child = null;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_nonViewboxGrid).Children).Add(child);
		}
	}

	public void OnImportsSatisfied()
	{
		ISimpleControlType item;
		while ((item = SimpleControls.Find((ISimpleControlType a) => string.IsNullOrEmpty(a.Name))) != null)
		{
			SimpleControls.Remove(item);
		}
		CommonSimpleControlsOrdered = CommonSimpleControls.OrderBy((ISimpleControlButtonSelectorsType a) => a.Weight).ToList();
		CommonSimpleControlsOrderedMinusBigControls = (from a in CommonSimpleControls
			orderby a.Weight
			where a.ContextHelpKey != "ContentEditorSlideTypePickerBuildingInstruction" && a.ContextHelpKey != "ContentEditorSlideTypePickerTable"
			select a).ToList();
		CommonSimpleControlsOrderedMinusBigControlsAndMore = (from a in CommonSimpleControls
			orderby a.Weight
			where a.ContextHelpKey != "ContentEditorSlideTypePickerBuildingInstruction" && a.ContextHelpKey != "ContentEditorSlideTypePickerTable" && a.ContextHelpKey != "ContentEditorSlideTypePickerVideo"
			select a).ToList();
		_simpleControlsItemsControl.ItemsSource = CommonSimpleControlsOrdered;
		((ItemsControl)_allControlsLisbox).ItemsSource = SimpleControls;
	}

	private void ChangeSimpleControlButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ChangeControl(((FrameworkElement)(Button)sender).DataContext.GetType());
	}

	private void More_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)_simpleControlsItemsControl).Visibility = (Visibility)1;
		((UIElement)_moreButton).Visibility = (Visibility)1;
		((UIElement)_allControls).Visibility = (Visibility)0;
	}

	private void _allControlsLisbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			ChangeControl(e.AddedItems[0].GetType());
		}
	}

	private void ChangeControl(Type type)
	{
		Attribute[] customAttributes = Attribute.GetCustomAttributes(type);
		string text = null;
		Attribute[] array = customAttributes;
		foreach (Attribute attribute in array)
		{
			if (attribute is ExportMetadataAttribute { Name: "UniqueID" } exportMetadataAttribute)
			{
				text = exportMetadataAttribute.Value as string;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			AbstractSimpleData mEFObject = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>(text);
			if (mEFObject == null)
			{
				throw new InvalidOperationException("Tried to create a SimpleData with an invalid unique ID. If you are a 3rd-Party-Control creator make your your xxxData.cs uniqueID matches your xxxSimpleControl.xaml.cs UniqueID");
			}
			GuidedHelpViewModel.ReplaceSimpleControl((DependencyObject)(object)this, mEFObject);
		}
	}

}
