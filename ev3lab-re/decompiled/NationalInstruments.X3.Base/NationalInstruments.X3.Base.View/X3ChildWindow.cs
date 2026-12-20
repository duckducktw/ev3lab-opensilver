using System;
using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View;

public abstract class X3ChildWindow : ChildWindow
{
	private bool _opened;

	private WeakReference _previousCommandManagerOverridingTarget;

	private WeakReference _previouslyFocused;

	private IShowHideSheetOfGlass _studioWindow;

	private bool _calledCorrectShow;

	private bool _showHasBeenCalled;

	protected ImageButton CloseButton { get; private set; }

	public abstract ModalityState ModalityState { get; }

	public virtual bool ResetOnSizeChange => false;

	public virtual Style ChildWindowStyle
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			return (Style)Application.Current.Resources[(object)"X3ChildWindowStyle"];
		}
	}

	public X3ChildWindow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		NiCommandCompat.AddRootVisualHandlers((UIElement)(object)this);
		((FrameworkElement)this).Loaded += X3ChildWindow_Loaded;
		((UIElement)this).MouseRightButtonDown += X3ChildWindow_MouseRightButtonDown;
		((FrameworkElement)this).Language = XmlLanguage.GetLanguage(X3Localizer.Culture.Name);
	}

	private void X3ChildWindow_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void X3ChildWindow_Loaded(object sender, RoutedEventArgs e)
	{
		if (!_calledCorrectShow)
		{
			X3Log.DebugLog.Assert(condition: false, "Have !_calledCorrectShow in X3ChildWindow_Loaded - either ChildWindow was closed quickly after open, or someone is breaking the rules and calling ChildWindow.Show directly. You must call X3ChildWindow.Show!");
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		((Control)this).FontFamily = (FontFamily)Application.Current.Resources[(object)"ApplicationFontFamily"];
		((FrameworkElement)this).Style = ChildWindowStyle;
		base.OnApplyTemplate();
		CloseButton = (from a in VisualTreeWalker.FindVisualChildren<ImageButton>((DependencyObject)(object)this)
			where ((FrameworkElement)a).Name == "CloseButton"
			select a).SingleOrDefault();
		if (ResetOnSizeChange)
		{
			FrameworkElement val = (FrameworkElement)((ContentControl)this).Content;
			val.SizeChanged += LayoutRoot_SizeChanged;
		}
	}

	private void LayoutRoot_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		ForceSizeChange();
	}

	public void ForceSizeChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)VisualTreeHelper.GetChild((DependencyObject)(object)this, 0);
		FrameworkElement val2 = (FrameworkElement)val.FindName("ContentRoot");
		val2.Width = double.NaN;
		val2.Height = double.NaN;
		TransformGroup val3 = (TransformGroup)((UIElement)val2).RenderTransform;
		foreach (TranslateTransform item in ((IEnumerable)val3.Children).OfType<TranslateTransform>())
		{
			if (item != null)
			{
				item.X = 0.0;
				item.Y = 0.0;
			}
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		OnLostFocusMustBeImplementedInLeafAndMustSealImplementer();
	}

	public abstract void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer();

	public new void Show()
	{
		bool flag = !_showHasBeenCalled;
		_showHasBeenCalled = true;
		_calledCorrectShow = true;
		if (!_opened)
		{
			X3ChildWindowManager.Register(this);
			if (ModalityState != ModalityState.None)
			{
				object focusedElement = FocusManager.GetFocusedElement();
				Control val = (Control)((focusedElement is Control) ? focusedElement : null);
				if (val != null)
				{
					_previouslyFocused = new WeakReference(val);
				}
				if (flag)
				{
					((UIElement)(object)this).GetCommandBindings();
					CommandManager.AddCanExecuteHandler((UIElement)(object)this, (object sender, CanExecuteRoutedEventArgs e) =>
					{
						if (!e.Handled)
						{
							e.CanExecute = false;
							e.Handled = true;
						}
					});
				}
				_previousCommandManagerOverridingTarget = new WeakReference(NiCommandCompat.OverridingTarget);
				NiCommandCompat.OverridingTarget = (UIElement)(object)this;
			}
		}
		base.Show();
		if (!_opened)
		{
			OnReallyShow();
			_opened = true;
			DocumentEditSite documentEditSite = null;
			if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				documentEditSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			}
			if (flag)
			{
				if (ModalityState != ModalityState.None && !RootEditSite.DoNotUseMe((DependencyObject)(object)this))
				{
					RootEditSite editSite = RootEditSite.GetEditSite((DependencyObject)(object)this);
					IProvideSuperModalX3ChildWindowCommands exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IProvideSuperModalX3ChildWindowCommands>();
					exportedValue.ProvideCommands((UIElement)(object)this);
				}
				if (ModalityState == ModalityState.Modal && documentEditSite != null)
				{
					IProvideModalX3ChildWindowCommands exportedValue2 = documentEditSite.Host.CompositionContainer.GetExportedValue<IProvideModalX3ChildWindowCommands>();
					exportedValue2.ProvideCommands((UIElement)(object)this);
				}
			}
			UIElement rootVisual = Application.Current.RootVisual;
			Control val2 = (Control)(object)((rootVisual is Control) ? rootVisual : null);
			if (val2 != null)
			{
				val2.IsEnabled = true;
			}
			if (ModalityState == ModalityState.SuperModal)
			{
				Grid val3 = (from a in VisualTreeWalker.FindVisualChildren<Grid>((DependencyObject)(object)this)
					where ((FrameworkElement)a).Name == "Overlay"
					select a).Single();
				if (val3 != null)
				{
					((Panel)val3).Background = (Brush)(object)Brushes.Transparent;
					((FrameworkElement)val3).Width = double.NaN;
					((FrameworkElement)val3).Height = double.NaN;
				}
				else
				{
					X3Log.DebugLog.Assert(condition: false, "SuperModal without Overlay?");
				}
			}
			else if (!X3ChildWindowManager.HasSuperModalOpen() && ModalityState == ModalityState.Modal && documentEditSite != null)
			{
				IUserInterface exportedValue3 = documentEditSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
				_studioWindow = exportedValue3.ActiveRootVisual as IShowHideSheetOfGlass;
				_studioWindow.ShowPopUpSheetOfGlass();
			}
		}
		((Control)this).Focus();
	}

	protected virtual void OnReallyShow()
	{
	}

	protected virtual void OnReallyClosed()
	{
	}

	public void DoCloseWhenPossible()
	{
		X3ChildWindowManager.CloseWhenPossible(this);
	}

	protected override void OnClosed(EventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		base.OnClosed(e);
		if (!_opened)
		{
			return;
		}
		OnReallyClosed();
		_calledCorrectShow = false;
		_opened = false;
		X3ChildWindowManager.Unregister(this);
		if (_previousCommandManagerOverridingTarget != null)
		{
			NiCommandCompat.OverridingTarget = (UIElement)_previousCommandManagerOverridingTarget.Target;
		}
		UIElement rootVisual = Application.Current.RootVisual;
		if (rootVisual != null)
		{
			((DependencyObject)rootVisual).SetValue(Control.IsEnabledProperty, (object)true);
		}
		if (!X3ChildWindowManager.HasModalOpen() && _studioWindow != null)
		{
			_studioWindow.HidePopUpSheetOfGlass();
		}
		if (_previouslyFocused != null && _previouslyFocused.Target != null)
		{
			((Control)_previouslyFocused.Target).Focus();
		}
		else if (!X3ChildWindowManager.HasSuperModalOpen() && !X3ChildWindowManager.HasModalOpen() && rootVisual is Control)
		{
			object focusedElement = FocusManager.GetFocusedElement();
			Control val = (Control)((focusedElement is Control) ? focusedElement : null);
			if (val == null || !(VisualTreeWalker.FindUltimateAncestor((DependencyObject)(object)val) is IPage))
			{
				((Control)rootVisual).Focus();
			}
		}
		if (ModalityState != ModalityState.None)
		{
			X3ChildWindowManager.CloseWaitingWindows();
		}
	}

	public void HideCloseButton()
	{
		if (CloseButton != null)
		{
			((UIElement)CloseButton).Visibility = (Visibility)1;
		}
	}

	public void ShowCloseButton()
	{
		if (CloseButton != null)
		{
			((UIElement)CloseButton).Visibility = (Visibility)0;
		}
	}
}
