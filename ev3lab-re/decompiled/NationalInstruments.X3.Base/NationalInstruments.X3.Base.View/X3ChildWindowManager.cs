using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View;

public static class X3ChildWindowManager
{
	private static Stack<X3ChildWindow> _modalAndSuperModalWindows = new Stack<X3ChildWindow>();

	private static List<X3ChildWindow> _allWindowsEvenNonModal = new List<X3ChildWindow>();

	private static List<X3ChildWindow> _closeWhenPossible = new List<X3ChildWindow>();

	public static void Register(X3ChildWindow window)
	{
		if (!_allWindowsEvenNonModal.Contains(window))
		{
			_allWindowsEvenNonModal.Add(window);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, "Register when already in X3ChildWindowManager" + Environment.NewLine + GetStateSummary(window));
		}
		if (window.ModalityState != ModalityState.None)
		{
			if (!_modalAndSuperModalWindows.Contains(window))
			{
				_modalAndSuperModalWindows.Push(window);
				RefreshForModalityChange();
			}
			else
			{
				X3Log.DebugLog.Assert(_modalAndSuperModalWindows.Peek() == window, "AddWindow that is in _modalAndSuperModalWindows but not on the top of the stack?" + Environment.NewLine + GetStateSummary(window));
			}
		}
	}

	private static string GetStringForWindow(X3ChildWindow window)
	{
		if (window is ToolChildWindow)
		{
			ToolChildWindow toolChildWindow = (ToolChildWindow)window;
			if (toolChildWindow.InnerContent != null)
			{
				return "ToolChildWindow (" + toolChildWindow.InnerContent.GetType().ToString() + ")";
			}
			return "ToolChildWindow (null content)";
		}
		return ((object)window).GetType().ToString();
	}

	private static string GetStateSummary(X3ChildWindow window)
	{
		return "Window operating on: " + GetStringForWindow(window) + Environment.NewLine + "Stack contents: " + string.Join(", ", _modalAndSuperModalWindows.Select((X3ChildWindow t) => GetStringForWindow(t))) + Environment.NewLine + "Window list: " + string.Join(", ", _allWindowsEvenNonModal.Select((X3ChildWindow t) => GetStringForWindow(t)));
	}

	private static void RefreshForModalityChange()
	{
		bool flag = false;
		foreach (X3ChildWindow modalAndSuperModalWindow in _modalAndSuperModalWindows)
		{
			((UIElement)modalAndSuperModalWindow).IsHitTestVisible = !flag;
			((Control)modalAndSuperModalWindow).IsEnabled = !flag;
			flag |= modalAndSuperModalWindow.ModalityState != ModalityState.None;
		}
		foreach (X3ChildWindow item in _allWindowsEvenNonModal.Except(_modalAndSuperModalWindows))
		{
			((UIElement)item).IsHitTestVisible = !flag;
			((Control)item).IsEnabled = !flag;
		}
	}

	public static void Unregister(X3ChildWindow window)
	{
		if (_allWindowsEvenNonModal.Contains(window))
		{
			_allWindowsEvenNonModal.Remove(window);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, "Trying to unregister window that is not in X3ChildWindowManager" + Environment.NewLine + GetStateSummary(window));
		}
		if (_modalAndSuperModalWindows.Contains(window))
		{
			if (_modalAndSuperModalWindows.Peek() == window)
			{
				_modalAndSuperModalWindows.Pop();
				RefreshForModalityChange();
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, "Trying to unregister window that is not on top of stack" + Environment.NewLine + GetStateSummary(window));
			}
		}
	}

	public static void CloseWhenPossible(X3ChildWindow x3ChildWindow)
	{
		if (_modalAndSuperModalWindows.Any() && _modalAndSuperModalWindows.Peek() == x3ChildWindow)
		{
			x3ChildWindow.Close();
		}
		else if (_modalAndSuperModalWindows.Contains(x3ChildWindow))
		{
			_closeWhenPossible.Add(x3ChildWindow);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, "Call to CloseWhenPossible for window not in _modalAndSuperModalWindows");
		}
	}

	public static void CloseWaitingWindows()
	{
		if (_modalAndSuperModalWindows.Any())
		{
			X3ChildWindow x3ChildWindow = _modalAndSuperModalWindows.Peek();
			if (_closeWhenPossible.Contains(x3ChildWindow))
			{
				_closeWhenPossible.Remove(x3ChildWindow);
				x3ChildWindow.Close();
			}
		}
	}

	public static bool HasModalOpen()
	{
		return _modalAndSuperModalWindows.Where((X3ChildWindow a) => a.ModalityState == ModalityState.Modal).Any();
	}

	public static bool HasSuperModalOpen()
	{
		return _modalAndSuperModalWindows.Where((X3ChildWindow a) => a.ModalityState == ModalityState.SuperModal).Any();
	}
}
