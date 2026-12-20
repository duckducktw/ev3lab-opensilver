using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.Presentation;

public partial class ProjectItemControl : UserControl
{
	private bool _didInit;

	private Brush _originalBackground;

	private bool _highlighted;

	private ProjectInsertionAdorner _insertionAdorner;

	private bool _trackRename;












	private ProjectExplorerItem AssociatedProjectExplorerItem => ((FrameworkElement)this).DataContext as ProjectExplorerItem;

	private DragOrClickHelper DragOrClickHelper { get; set; }

	private MouseClickManager MouseClickManager { get; set; }

	public ProjectItemControl()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).AllowDrop = true;
		DragDrop.AddDragOverHandler((DependencyObject)(object)this, OnDragOver);
		DragDrop.AddDragLeaveHandler((DependencyObject)(object)this, OnDragLeave);
		DragDrop.AddDragEnterHandler((DependencyObject)(object)this, OnDragEnter);
		DragDrop.AddDropHandler((DependencyObject)(object)this, OnDrop);
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		MouseClickManager = new MouseClickManager(400);
		MouseClickManager.DoubleClick += OnDoubleClick;
		DragOrClickHelper = new DragOrClickHelper((FrameworkElement)(object)this);
		DragOrClickHelper.PeformDrag += HandlePerformDrag;
		((FrameworkElement)this).Loaded += ItemControlLoaded;
	}

	private void ItemControlLoaded(object sender, RoutedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (!_didInit)
		{
			_didInit = true;
			if (AssociatedProjectExplorerItem.Envoy is SourceFileReference || AssociatedProjectExplorerItem is ProjectRootItem)
			{
				ToolTip val = new ToolTip();
				ToolTipService.SetToolTip((DependencyObject)(object)this, (object)val);
				Binding val2 = new Binding("FullPath");
				val2.Mode = (BindingMode)1;
				val2.Source = ((FrameworkElement)this).DataContext;
				((FrameworkElement)val).SetBinding(ContentControl.ContentProperty, val2);
			}
		}
	}

	private void OnDoubleClick(object sender, MouseButtonEventArgs e)
	{
		AssociatedProjectExplorerItem.EditDocument();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!AssociatedProjectExplorerItem.IsSelected)
		{
			AssociatedProjectExplorerItem.IsSelected = true;
		}
		MouseClickManager.HandleClick(sender, e);
	}

	private void HandlePerformDrag(object sender, EventArgs e)
	{
		StartDrag();
	}

	private void StartDrag()
	{
		((UIElement)this).ReleaseMouseCapture();
		NationalInstruments.Core.Platform.Restricted.IDataObject dataObject;
		if (AssociatedProjectExplorerItem.CanDrag())
		{
			dataObject = AssociatedProjectExplorerItem.CreateDragDropData();
			AssociatedProjectExplorerItem.OnDrag(dataObject);
		}
		else
		{
			dataObject = new NationalInstruments.Core.Platform.Restricted.DataObject("ProjectExplorerEmptyData", string.Empty);
			AssociatedProjectExplorerItem.AddMergeScriptData(dataObject);
		}
		DragDropSupport.PlatformDoDragDrop((DependencyObject)(object)this, dataObject, DragDropEffects.All, null);
	}

	private void OnDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ProjectExplorerItem dragDropData = ProjectExplorerItem.GetDragDropData(e.Data);
		ProjectExplorerItem projectExplorerItem = DecideDropTarget(dragDropData, e.GetPosition((UIElement)(object)this), out var insertionIndex, out var targetHasChanged);
		if (projectExplorerItem.CanDrop(e.Data))
		{
			if (targetHasChanged)
			{
				if (IsDropItemMoving(dragDropData, projectExplorerItem, insertionIndex))
				{
					CreateInsertionAdorner();
				}
			}
			else if (!object.ReferenceEquals(dragDropData, ((FrameworkElement)this).DataContext))
			{
				HightlightItem(highlight: true);
			}
			e.Effects = DragDropEffects.Move;
		}
		else
		{
			e.Effects = DragDropEffects.None;
		}
		e.Handled = true;
	}

	private void OnDragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ProjectExplorerItem dragDropData = ProjectExplorerItem.GetDragDropData(e.Data);
		ProjectExplorerItem projectExplorerItem = DecideDropTarget(dragDropData, e.GetPosition((UIElement)(object)this), out var insertionIndex, out var targetHasChanged);
		if (projectExplorerItem.CanDrop(e.Data))
		{
			if (targetHasChanged)
			{
				if (IsDropItemMoving(dragDropData, projectExplorerItem, insertionIndex))
				{
					if (_insertionAdorner == null)
					{
						HightlightItem(highlight: false);
						CreateInsertionAdorner();
					}
					InvalidateInsertionAdorner();
				}
			}
			else
			{
				RemoveInsertionAdorner();
				if (!object.ReferenceEquals(dragDropData, ((FrameworkElement)this).DataContext))
				{
					HightlightItem(highlight: true);
				}
			}
			e.Effects = DragDropEffects.Move;
		}
		else
		{
			RemoveInsertionAdorner();
			HightlightItem(highlight: false);
			e.Effects = DragDropEffects.None;
		}
		e.Handled = true;
	}

	private void OnDragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		RemoveInsertionAdorner();
		HightlightItem(highlight: false);
		e.Effects = DragDropEffects.None;
		e.Handled = true;
	}

	private void OnDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ProjectExplorerItem projectExplorerItem = DecideDropTarget(ProjectExplorerItem.GetDragDropData(e.Data), e.GetPosition((UIElement)(object)this), out var insertionIndex, out var _);
		ProjectExplorerItem.AddDropInsertionIndexData(e.Data, insertionIndex);
		projectExplorerItem.OnDrop(e.Data);
		RemoveInsertionAdorner();
		HightlightItem(highlight: false);
		e.Handled = true;
	}

	internal static bool IsDropItemMoving(ProjectExplorerItem dropItem, ProjectExplorerItem targetItem, int insertionIndex)
	{
		if (!dropItem.IsChildOf(targetItem))
		{
			return true;
		}
		return insertionIndex != targetItem.IndexOfItem(dropItem);
	}

	private static bool IsInFirstHalf(FrameworkElement container, Point clickedPoint)
	{
		return clickedPoint.Y < container.ActualHeight / 2.0;
	}

	internal ProjectExplorerItem DecideDropTarget(ProjectExplorerItem dropItem, Point positionRelativeToItem, out int insertionIndex, out bool targetHasChanged)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ProjectExplorerItem associatedProjectExplorerItem = AssociatedProjectExplorerItem;
		if (associatedProjectExplorerItem.Parent != null && associatedProjectExplorerItem.Parent != null && IsInFirstHalf((FrameworkElement)(object)this, positionRelativeToItem))
		{
			insertionIndex = associatedProjectExplorerItem.Parent.IndexOfItem(associatedProjectExplorerItem);
			if (dropItem != null)
			{
				int num = associatedProjectExplorerItem.Parent.IndexOfItem(dropItem);
				if (num != -1 && num < insertionIndex)
				{
					insertionIndex--;
				}
			}
			targetHasChanged = true;
			return associatedProjectExplorerItem.Parent;
		}
		insertionIndex = -1;
		targetHasChanged = false;
		return associatedProjectExplorerItem;
	}

	internal void HightlightItem(bool highlight)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (highlight != _highlighted)
		{
			if (highlight)
			{
				_originalBackground = ((Panel)StackPanel).Background;
				((Panel)StackPanel).Background = (Brush)new SolidColorBrush(SystemColors.ControlLightColor);
				_highlighted = true;
			}
			else
			{
				((Panel)StackPanel).Background = _originalBackground;
				_originalBackground = null;
				_highlighted = false;
			}
		}
	}

	public void CreateInsertionAdorner()
	{
		_insertionAdorner = new ProjectInsertionAdorner(this);
	}

	public void RemoveInsertionAdorner()
	{
		if (_insertionAdorner != null)
		{
			_insertionAdorner.Detach();
			_insertionAdorner = null;
		}
	}

	public void InvalidateInsertionAdorner()
	{
		if (_insertionAdorner != null)
		{
			((FrameworkElement)(object)_insertionAdorner).InvalidateVisual();
		}
	}

	public void StartRename()
	{
		if (AssociatedProjectExplorerItem is ProjectFolderItem)
		{
			_trackRename = true;
			TextBox.Text = AssociatedProjectExplorerItem.DisplayName;
			((UIElement)TextBlock).Visibility = (Visibility)1;
			((UIElement)TextBox).Visibility = (Visibility)0;
			((Control)TextBox).Focus();
			TextBox.SelectionLength = TextBlock.Text.Length;
		}
		else
		{
			AssociatedProjectExplorerItem.OnRename(string.Empty);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void FinishRename()
	{
		if (TextBox.Text != TextBlock.Text)
		{
			ProjectExplorerItem projectExplorerItem = ((FrameworkElement)this).DataContext as ProjectExplorerItem;
			QualifiedName newName = new QualifiedName(TextBox.Text);
			if (ValidateName(newName, projectExplorerItem))
			{
				projectExplorerItem.OnRename(TextBox.Text);
			}
		}
		((UIElement)TextBox).Visibility = (Visibility)1;
		((UIElement)TextBlock).Visibility = (Visibility)0;
		_trackRename = false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private bool ValidateName(QualifiedName newName, ProjectExplorerItem projectItem)
	{
		foreach (ProjectExplorerItem projectItemChild in projectItem.Parent.ProjectItemChildren)
		{
			if (projectItemChild.QualifiedName == newName)
			{
				return false;
			}
		}
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (_trackRename)
		{
			FinishRename();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void TextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (_trackRename && e != null && (int)e.Key == 3)
		{
			FinishRename();
		}
	}

}
