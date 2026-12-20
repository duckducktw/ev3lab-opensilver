using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Windows;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.ViewModel;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityEditorStudentSlideFilmstrip : UserControl
{
	private int? _oldIndex;





	public ActivityEditorStudentSlideFilmstrip()
	{
		InitializeComponent();
		_myListBoxDragDropTarget.ItemDragStarting += _myListBoxDragDropTarget_ItemDragStarting;
		_myListBoxDragDropTarget.Drop += _myListBoxDragDropTarget_Drop;
		_myListBoxDragDropTarget.ItemDragCompleted += _myListBoxDragDropTarget_ItemDragCompleted;
		_myListBoxDragDropTarget.ItemDroppedOnTarget += _myListBoxDragDropTarget_ItemDroppedOnTarget;
	}

	private void _myListBoxDragDropTarget_ItemDragStarting(object sender, ItemDragEventArgs e)
	{
		if (e.Data is SelectionCollection { Count: >1 })
		{
			e.Cancel = true;
			e.Handled = true;
		}
	}

	private void _myListBoxDragDropTarget_ItemDroppedOnTarget(object sender, ItemDragEventArgs e)
	{
		e.Cancel = true;
		e.Handled = true;
	}

	private void _myListBoxDragDropTarget_ItemDragCompleted(object sender, ItemDragEventArgs e)
	{
		if (!e.Cancel && (e.AllowedEffects & DragDropEffects.Move) == DragDropEffects.Move)
		{
			DependencyObject dragSource = e.DragSource;
			ObservableCollection<SlideThumbnailData> observableCollection = (ObservableCollection<SlideThumbnailData>)((ItemsControl)((dragSource is ListBox) ? dragSource : null)).ItemsSource;
			SelectionCollection selectionCollection = e.Data as SelectionCollection;
			if (_oldIndex.HasValue && selectionCollection != null && selectionCollection.Count == 1)
			{
				SlideThumbnailData item = selectionCollection[0].Item as SlideThumbnailData;
				int num = observableCollection.IndexOf(item);
				int value = _oldIndex.Value;
				if (num >= 0 && value >= 0 && num != value)
				{
					GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
					if (guidedHelpViewModel != null)
					{
						observableCollection.RemoveAt(num);
						observableCollection.Insert(value, item);
						guidedHelpViewModel.MoveRootSlide(value, num);
					}
				}
			}
		}
		_oldIndex = null;
	}

	private void _myListBoxDragDropTarget_Drop(object sender, Microsoft.Windows.DragEventArgs args)
	{
		if ((args.AllowedEffects & DragDropEffects.Move) != DragDropEffects.Move)
		{
			return;
		}
		object data = args.Data.GetData(args.Data.GetFormats()[0]);
		ItemDragEventArgs e = data as ItemDragEventArgs;
		SelectionCollection selectionCollection = e.Data as SelectionCollection;
		if (!e.Cancel && selectionCollection != null && selectionCollection.Count > 0)
		{
			Selection selection = selectionCollection[0];
			if (selection.Index.HasValue)
			{
				_oldIndex = selection.Index.Value;
			}
		}
	}

	private void SlideThumbnail_Click(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		GuidedHelpViewModel guidedHelpViewModel = (GuidedHelpViewModel)((FrameworkElement)this).DataContext;
		SlideThumbnailData slideThumbnailData = (SlideThumbnailData)((FrameworkElement)(Button)sender).DataContext;
		guidedHelpViewModel.GoToSlide(slideThumbnailData.ParentStudentSlide, slideThumbnailData.Slide);
	}

}
