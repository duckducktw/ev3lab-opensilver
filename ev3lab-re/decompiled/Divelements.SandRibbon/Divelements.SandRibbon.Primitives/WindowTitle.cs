using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon.Primitives;

[TemplateVisualState(GroupName = "TitleState", Name = "Both")]
[TemplateVisualState(GroupName = "TitleState", Name = "None")]
[TemplateVisualState(GroupName = "TitleState", Name = "ApplicationNameOnly")]
[TemplateVisualState(GroupName = "TitleState", Name = "TitleOnly")]
public class WindowTitle : Control
{
	public static readonly DependencyProperty ApplicationNameProperty;

	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty IsActiveProperty;

	public bool IsActive
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsActiveProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsActiveProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public string ApplicationName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ApplicationNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ApplicationNameProperty, (object)value);
		}
	}

	static WindowTitle()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(WindowTitle), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)xe108d7e3254a71e2));
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(WindowTitle), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x57174c3095f3278e));
		IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(WindowTitle), new PropertyMetadata((object)true));
	}

	public WindowTitle()
	{
		base.DefaultStyleKey = typeof(WindowTitle);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		xf3bba7f21e7e47ff();
	}

	private void xf3bba7f21e7e47ff()
	{
		if (ApplicationName.Length != 0 && Title.Length != 0)
		{
			VisualStateManager.GoToState((Control)(object)this, "Both", false);
		}
		else if (ApplicationName.Length != 0)
		{
			VisualStateManager.GoToState((Control)(object)this, "ApplicationNameOnly", false);
		}
		else if (Title.Length != 0)
		{
			VisualStateManager.GoToState((Control)(object)this, "TitleOnly", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "None", false);
		}
	}

	private static void x57174c3095f3278e(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTitle windowTitle = (WindowTitle)(object)x4bbc2c453c470189;
		windowTitle.xf3bba7f21e7e47ff();
	}

	private static void xe108d7e3254a71e2(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		WindowTitle windowTitle = (WindowTitle)(object)x4bbc2c453c470189;
		windowTitle.xf3bba7f21e7e47ff();
	}
}
