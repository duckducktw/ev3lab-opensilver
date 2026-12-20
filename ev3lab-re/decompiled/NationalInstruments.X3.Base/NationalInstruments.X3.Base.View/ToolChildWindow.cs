using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View;

public sealed partial class ToolChildWindow : X3ChildWindow
{
	private ModalityState? _modalityState;



	public override ModalityState ModalityState
	{
		get
		{
			if (_modalityState.HasValue)
			{
				return _modalityState.Value;
			}
			X3Log.DebugLog.Assert(condition: false, "_modalityState is null!");
			return ModalityState.SuperModal;
		}
	}

	public override bool ResetOnSizeChange => true;

	public Action OnClosedAction { get; set; }

	public IToolChildWindowContent InnerContent
	{
		get
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Count > 0)
			{
				return (IToolChildWindowContent)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0];
			}
			return null;
		}
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	public ToolChildWindow()
	{
		InitializeComponent();
	}

	public void ShowAndInitWindow(IToolChildWindowContent content)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		_modalityState = content.ModalityState;
		content.SetupContent(this);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)content);
		Show();
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		if (OnClosedAction != null)
		{
			OnClosedAction();
		}
	}

}
