using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityEditorSlideFilmstrip : UserControl
{
	public static readonly DependencyProperty TeacherVersionProperty = DependencyProperty.Register("TeacherVersion", typeof(bool?), typeof(ActivityEditorSlideFilmstrip), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateFilmstrip));



	public static void UpdateFilmstrip(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		ActivityEditorSlideFilmstrip activityEditorSlideFilmstrip = (ActivityEditorSlideFilmstrip)(object)dependencyObject;
		if (e.OldValue != e.NewValue && e.NewValue != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)activityEditorSlideFilmstrip.LayoutRoot).Children).Clear();
			if ((bool)e.NewValue)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)activityEditorSlideFilmstrip.LayoutRoot).Children).Add((UIElement)(object)new ActivityEditorTeacherSlideFilmstrip());
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)activityEditorSlideFilmstrip.LayoutRoot).Children).Add((UIElement)(object)new ActivityEditorStudentSlideFilmstrip());
			}
		}
	}

	public ActivityEditorSlideFilmstrip()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(TeacherVersionProperty, new Binding("TeacherVersion"));
	}

	[DebuggerNonUserCode]
	static ActivityEditorSlideFilmstrip()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
