using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Windows;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class X3ListBoxDragDropTarget : ListBoxDragDropTarget
{
	private bool _hasQueriedContinueDrag;

	private bool _cancelStuckDrag;

	public bool IsMouseDown { get; private set; }

	public X3ListBoxDragDropTarget()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleMouseLeftButtonDown), true);
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(HandleMouseLeftButtonUp), true);
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = true;
		_cancelStuckDrag = false;
		_hasQueriedContinueDrag = false;
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = false;
		if (!_hasQueriedContinueDrag)
		{
			_cancelStuckDrag = true;
		}
	}

	protected override void OnItemDragStarting(ItemDragEventArgs eventArgs)
	{
		if (IsMouseDown)
		{
			base.OnItemDragStarting(eventArgs);
			return;
		}
		eventArgs.Cancel = true;
		eventArgs.Handled = true;
	}

	protected override void OnQueryContinueDrag(QueryContinueDragEventArgs args)
	{
		if (_cancelStuckDrag)
		{
			args.Action = DragAction.Cancel;
			args.Handled = true;
		}
		else
		{
			_hasQueriedContinueDrag = true;
		}
		base.OnQueryContinueDrag(args);
	}
}
