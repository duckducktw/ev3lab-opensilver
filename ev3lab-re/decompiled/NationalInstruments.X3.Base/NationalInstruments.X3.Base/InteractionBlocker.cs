using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

public class InteractionBlocker
{
	private sealed class BlockInteractionChildWindow : X3ChildWindow
	{
		private TextBox _textBox;

		public override ModalityState ModalityState => ModalityState.SuperModal;

		public BlockInteractionChildWindow()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			_textBox = new TextBox();
			((ContentControl)this).Content = _textBox;
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			((Control)CloseButton).IsEnabled = false;
			((UIElement)this).Opacity = 0.0;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)_textBox).Focus();
			}));
		}

		public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
		{
			Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
			((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
		}
	}

	private BlockInteractionChildWindow _blockInteractionChildWindow;

	private object _lockObject = new object();

	private int _blockCount;

	public bool CurrentlyBlocking
	{
		get
		{
			lock (_lockObject)
			{
				return _blockCount > 0;
			}
		}
	}

	public void StartBlocking()
	{
		bool flag = false;
		lock (_lockObject)
		{
			if (_blockCount == 0)
			{
				flag = true;
			}
			_blockCount++;
		}
		if (flag)
		{
			CreateIfNecessaryThenShow();
		}
	}

	public void StopBlocking()
	{
		bool flag = false;
		lock (_lockObject)
		{
			_blockCount--;
			if (_blockCount == 0)
			{
				flag = true;
			}
			if (_blockCount < 0)
			{
				X3Log.DebugLog.Assert(condition: false, "_blockCount < 0");
				_blockCount = 0;
			}
		}
		if (flag)
		{
			Close();
		}
	}

	private void CreateIfNecessaryThenShow()
	{
		((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (_blockInteractionChildWindow == null)
			{
				_blockInteractionChildWindow = new BlockInteractionChildWindow();
			}
			_blockInteractionChildWindow.Show();
		}));
	}

	private void Close()
	{
		((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)(() =>
		{
			_blockInteractionChildWindow.DoCloseWhenPossible();
		}));
	}
}
