using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

[Export(typeof(DesignerHierarchicalSingleBoxPalette))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public partial class DesignerHierarchicalSingleBoxPalette : DesignerPalette
{
	private PaletteElement _dragStartElement;

	private DesignerPaletteImageAdorner _imageAdorner;

	private bool _mouseDown;

	public static readonly DependencyProperty InternalPaletteProperty = DependencyProperty.RegisterAttached("InternalPalette", typeof(DesignerHierarchicalSingleBoxPalette), typeof(DesignerHierarchicalSingleBoxPalette), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));







	private DesignerHierarchicalSingleBoxPalette InternalPalette
	{
		get
		{
			return (DesignerHierarchicalSingleBoxPalette)((DependencyObject)(object)this).GetInheritedValue(InternalPaletteProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InternalPaletteProperty, (object)value);
		}
	}

	private AdornerLayer _adornerLayer => AdornerLayer.GetAdornerLayer((UIElement)(object)_mainContentGrid);

	private Dictionary<PaletteElementLeaf, SelectedItemControl> LeafItems { get; set; }

	internal Collection<PaletteElementCategory> IsExpanded { get; set; }

	protected override void OnOptionsChanged()
	{
		base.OnOptionsChanged();
		SetTemplates(refreshElements: false);
	}

	protected override void OnPaletteLayoutChanged()
	{
		base.OnPaletteLayoutChanged();
		SetTemplates(refreshElements: false);
	}

	protected override void OnSelectedElementsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnSelectedElementsChanged(e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			foreach (PaletteElementLeaf item in e.NewItems.OfType<PaletteElementLeaf>())
			{
				SetChecked(item, isChecked: true);
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			foreach (PaletteElementLeaf item2 in e.OldItems.OfType<PaletteElementLeaf>())
			{
				SetChecked(item2, isChecked: false);
			}
			break;
		case NotifyCollectionChangedAction.Replace:
			throw new NotImplementedException("Not implemented");
		case NotifyCollectionChangedAction.Reset:
			throw new NotImplementedException("Not implemented.");
		}
		EnsureImageAdorner();
	}

	private void AdjustImageAdorner(Point point)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (Options.SupportsDropImage)
		{
			_imageAdorner.Position = point.Offseted(-16.0, -16.0);
		}
	}

	private void EnsureImageAdorner()
	{
		if (!Options.SupportsDropImage || _adornerLayer == null)
		{
			return;
		}
		if (SelectedElements.Count() == 1)
		{
			_imageAdorner.SetImagePath(SelectedElements.First().ImagePath);
			if (((FrameworkElement)_imageAdorner).Parent == null)
			{
				_adornerLayer.Add(_imageAdorner);
			}
		}
		else if (SelectedElements.Count() > 1)
		{
			if (((FrameworkElement)_imageAdorner).Parent == null)
			{
				_adornerLayer.Add(_imageAdorner);
			}
		}
		else
		{
			RemoveImageAdorner();
		}
	}

	private void RemoveImageAdorner()
	{
		if (Options.SupportsDropImage && _adornerLayer != null)
		{
			_adornerLayer.Remove(_imageAdorner);
		}
	}

	private void DoFullRefresh(PaletteElementCategory category)
	{
		category.RefreshDisplayNodes();
		foreach (PaletteElementCategory item in category.Elements.OfType<PaletteElementCategory>())
		{
			DoFullRefresh(item);
		}
	}

	private void SetChecked(PaletteElementLeaf leaf, bool isChecked)
	{
		SelectedItemControl value = null;
		if (LeafItems.TryGetValue(leaf, out value))
		{
			value.IsSelected = isChecked;
		}
	}

	private void ItemLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is SelectedItemControl selectedItemControl && ((FrameworkElement)selectedItemControl).DataContext is PaletteElementLeaf key)
		{
			LeafItems[key] = selectedItemControl;
		}
	}

	private void DesignerPalette_MouseLeave(object sender, MouseEventArgs e)
	{
		RemoveImageAdorner();
	}

	private void DesignerPalette_DragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		EnsureImageAdorner();
	}

	private void DesignerPalette_DragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		RemoveImageAdorner();
	}

	private void DesignerPalette_DragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		AdjustImageAdorner(e.GetPosition((UIElement)(object)this));
	}

	private void DesignerPalette_MouseEnter(object sender, MouseEventArgs e)
	{
		ProcessMouseEnter();
	}

	private void DropCreatePaletteElement(NationalInstruments.Core.Platform.Restricted.DragEventArgs e, PaletteElementCategory category)
	{
		if (category != null)
		{
			ProcessDropCreatePaletteElement(e.Data.GetData("System.String") as string, category);
			e.Handled = true;
		}
	}

	private void Image_ImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
	}

	internal void ProcessMouseEnter()
	{
		EnsureImageAdorner();
	}

	internal void ProcessMouseLeave()
	{
		RemoveImageAdorner();
	}

	internal void ProcessDropCreatePaletteElement(string data, PaletteElementCategory category)
	{
		if (category != null)
		{
			int num = 1;
			while (UniqueIDMap.ContainsKey("Custom " + num.ToString(CultureInfo.CurrentCulture)))
			{
				num++;
			}
			string text = "Custom " + num.ToString(CultureInfo.CurrentCulture);
			PaletteElementLeaf element = new PaletteElementLeaf(text, "Shell/Images/ni.png", text, data, text, 0.99);
			AddPaletteElement(category.UniqueId, element, saveChange: true, immediateDisplay: true);
		}
	}

	public DesignerHierarchicalSingleBoxPalette()
	{
		LeafItems = new Dictionary<PaletteElementLeaf, SelectedItemControl>();
		InitializeComponent();
		InternalPalette = this;
		_imageAdorner = new DesignerPaletteImageAdorner((UIElement)(object)_mainContentGrid);
		((UIElement)_imageAdorner).IsHitTestVisible = false;
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		DragDrop.AddDropHandler((DependencyObject)(object)this, OnDrop);
		DragDrop.AddDragEnterHandler((DependencyObject)(object)this, DesignerPalette_DragEnter);
		DragDrop.AddDragLeaveHandler((DependencyObject)(object)this, DesignerPalette_DragLeave);
		DragDrop.AddDragOverHandler((DependencyObject)(object)this, DesignerPalette_DragOver);
	}

	internal void CategoryDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		if ((e.Effects & DragDropEffects.Move) == DragDropEffects.Move && e.Data.GetDataPresent("System.String"))
		{
			FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
			if (val != null)
			{
				DropCreatePaletteElement(e, val.DataContext as PaletteElementCategory);
			}
		}
	}

	internal void OnDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		if ((e.Effects & DragDropEffects.Move) == DragDropEffects.Move && e.Data.GetDataPresent("System.String"))
		{
			DropCreatePaletteElement(e, PaletteBase.TopElement);
		}
	}

	internal void ProcessDragDropComplete()
	{
		ClearSelection();
		_dragStartElement = null;
		_mouseDown = false;
	}

	internal void ProcessMouseDragOver(object sender, UIPosition mousePosition)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSupport.UserStartedDrag(mousePosition) && _mouseDown)
		{
			((UIElement)(FrameworkElement)sender).ReleaseMouseCapture();
			DragInformation dragInformation = new DragInformation(SelectedElements.Select((PaletteElementLeaf elem) => elem.Target), string.Empty, DragAction.Placement);
			NationalInstruments.Core.Platform.Restricted.IDataObject dataObject = new NationalInstruments.Core.Platform.Restricted.DataObject("PersistentObject", dragInformation, autoConvert: true);
			dataObject.SetData("System.String", dragInformation.GenerateSerializedElements(), convert: true);
			DragDropSupport.PlatformDoDragDrop((DependencyObject)((sender is DependencyObject) ? sender : null), dataObject, DragDropEffects.Scroll | DragDropEffects.Copy, DragDropComplete);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "position", Justification = "TODO")]
	internal void ProcessMouseLeftButtonDown(PaletteElement sender, UIPosition position)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		_mouseDown = true;
		_dragStartElement = sender;
		if (_dragStartElement == null)
		{
			return;
		}
		if (((object)Keyboard.Modifiers).Equals((object)(ModifierKeys)2))
		{
			PaletteElementLeaf paletteElementLeaf = _dragStartElement as PaletteElementLeaf;
			if (SelectedElements.Contains(paletteElementLeaf))
			{
				RemoveSelectedItem(paletteElementLeaf);
			}
			else
			{
				AddSelectedItem(paletteElementLeaf);
			}
		}
		else
		{
			ClearSelection();
			AddSelectedItem(_dragStartElement as PaletteElementLeaf);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sender", Justification = "TODO")]
	internal void ProcessMouseLeftButtonUp(PaletteElementLeaf sender)
	{
		_dragStartElement = null;
		_mouseDown = false;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "leftButtonPressed", Justification = "TODO")]
	internal void ProcessMouseMove(bool leftButtonPressed, Point newPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AdjustImageAdorner(newPosition);
	}

	protected override void SetupViewComponents()
	{
		SetTemplates(refreshElements: true);
	}

	private void DesignerPalette_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((object)e.Key).Equals((object)(Key)8))
		{
			ClearSelection();
		}
		else
		{
			if (!((object)e.Key).Equals((object)(Key)19))
			{
				return;
			}
			bool flag = false;
			PaletteElementLeaf[] array = SelectedElements.ToArray();
			PaletteElementLeaf[] array2 = array;
			foreach (PaletteElementLeaf paletteElementLeaf in array2)
			{
				if (paletteElementLeaf.Dirty)
				{
					PaletteBase.RemovePaletteElement(paletteElementLeaf.UniqueId);
					RemovePaletteElement(paletteElementLeaf.UniqueId);
					RemoveSelectedItem(paletteElementLeaf);
					flag = true;
				}
			}
			if (flag)
			{
				RefreshViews(fullRefresh: true);
			}
		}
	}

	private void DesignerPalette_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ProcessMouseMove(leftButtonPressed: false, e.GetPosition((UIElement)(object)this));
	}

	private void DragDropComplete(DragDropEffects effects)
	{
		ProcessDragDropComplete();
	}

	private void ExpanderWithDrop_Collapsed(object sender, RoutedEventArgs e)
	{
		PaletteElementCategory item = ((FrameworkElement)((sender is FrameworkElement) ? sender : null)).DataContext as PaletteElementCategory;
		IsExpanded.Remove(item);
	}

	private void ExpanderWithDrop_Expanded(object sender, RoutedEventArgs e)
	{
		PaletteElementCategory item = ((FrameworkElement)((sender is FrameworkElement) ? sender : null)).DataContext as PaletteElementCategory;
		IsExpanded.Add(item);
	}

	private void LeafButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			((UIElement)val).CaptureMouse();
			((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
			ProcessMouseLeftButtonDown(val.DataContext as PaletteElementLeaf, new UIPosition());
		}
	}

	private void LeafButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			ProcessMouseLeftButtonUp(val.DataContext as PaletteElementLeaf);
			((UIElement)val).ReleaseMouseCapture();
		}
	}

	private void LeafButton_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)(object)this).PlatformRecordMouseEvent(e);
		UIPosition mousePosition = new UIPosition((FrameworkElement)sender, e);
		ProcessMouseDragOver(sender, mousePosition);
		Rect val = new Rect(0.0, 0.0, ((FrameworkElement)this).ActualWidth, ((FrameworkElement)this).ActualHeight);
		if (!val.Contains(e.GetPosition((UIElement)(object)this)))
		{
			RemoveImageAdorner();
		}
	}

	private void RefreshViews(bool fullRefresh)
	{
		if (fullRefresh)
		{
			DoFullRefresh(PaletteBase.TopElement);
		}
		PaletteItemsControl.ItemsSource = null;
		Collection<PaletteElement> collection = new Collection<PaletteElement>();
		collection.Add(PaletteBase.TopElement);
		PaletteItemsControl.ItemsSource = collection;
	}

	private void SetTemplates(bool refreshElements)
	{
		if (Options.Layout == PaletteLayout.Horizontal)
		{
			ItemsControl paletteItemsControl = PaletteItemsControl;
			object obj = ((FrameworkElement)this).Resources[(object)"TopElementVertical"];
			paletteItemsControl.ItemTemplate = (DataTemplate)((obj is DataTemplate) ? obj : null);
		}
		else
		{
			ItemsControl paletteItemsControl2 = PaletteItemsControl;
			object obj2 = ((FrameworkElement)this).Resources[(object)"TopElementHorizontal"];
			paletteItemsControl2.ItemTemplate = (DataTemplate)((obj2 is DataTemplate) ? obj2 : null);
		}
		RefreshViews(refreshElements);
	}

}
