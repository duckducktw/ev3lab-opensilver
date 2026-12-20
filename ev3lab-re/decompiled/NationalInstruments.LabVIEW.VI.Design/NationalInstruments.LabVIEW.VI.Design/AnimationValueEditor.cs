using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class AnimationValueEditor
{
	private PopupOverlay _popup;

	private ObservableCollection<TimelineData> _timelines;

	private Storyboard _storyboard;

	private FrameworkElement _selectedElement;

	private AnimationEditor _parent;

	private object _editor;

	public void EditValue(AnimationEditor parent, FrameworkElement selectedElement, ThumbSelectedInfo info, UIElement thumb, bool displayDeleteButton, ObservableCollection<TimelineData> timelines, Storyboard storyboard)
	{
		if (_popup == null)
		{
			_parent = parent;
			_timelines = timelines;
			_storyboard = storyboard;
			_selectedElement = selectedElement;
			if (info.Animation is DoubleAnimation || info.Animation is DoubleAnimationUsingKeyFrames)
			{
				EditDoubleValue((UserControl)(object)parent, info, thumb, displayDeleteButton);
			}
			else
			{
				EditColorValue((UserControl)(object)parent, info, thumb, displayDeleteButton);
			}
		}
	}

	private void EditDoubleValue(UserControl parent, ThumbSelectedInfo info, UIElement thumb, bool displayDeleteButton)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)parent);
		AnimationDoubleValueEditor editor = new AnimationDoubleValueEditor(info, displayDeleteButton);
		editor.ValueCapture += AnimationDoubleValueEditorCapture;
		editor.ValueComplete += AnimationDoubleValueEditorComplete;
		editor.ValueEscape += AnimationDoubleValueEditorEscape;
		editor.DeleteKeyFrame += AnimationDoubleValueEditorDeleteKeyFrame;
		((UIElement)editor).Measure(new Size(double.MaxValue, double.MaxValue));
		_editor = editor;
		_popup = editSite.ShowPopup((UIElement)(object)editor, thumb, Placement.BelowCenter);
		_popup.PopupClosed += AnimationDoubleValueEditorClosed;
		((DependencyObject)editor).Dispatcher.BeginInvoke((Action)(() =>
		{
			editor.SetFocus();
		}));
	}

	private void AnimationDoubleValueEditorCapture(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		string propertyName = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(e.Info.Animation).Path);
		double num = (double)CaptureValue(_selectedElement, propertyName);
		((AnimationDoubleValueEditor)sender).UpdateValue(num.ToString("G5", CultureInfo.CurrentCulture));
	}

	private void AnimationDoubleValueEditorClosed(object sender, EventArgs e)
	{
		AnimationDoubleValueEditor animationDoubleValueEditor = (AnimationDoubleValueEditor)_editor;
		int num = ((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).IndexOf(animationDoubleValueEditor.Info.Animation);
		ThumbSelectedInfo info = animationDoubleValueEditor.Info;
		info.Value = animationDoubleValueEditor.GetValueText();
		int index = num;
		if (double.TryParse((string)info.Value, out var result))
		{
			UpdateDoubleAnimationValue(info.Animation, info.KeyframeIndex, result);
			UpdateTimelineValue(info.KeyframeIndex, index, info.Value);
			_parent.UpdateParentProperty();
		}
		_popup.PopupClosed -= AnimationDoubleValueEditorClosed;
		_popup = null;
	}

	private void AnimationDoubleValueEditorComplete(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		int num = ((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).IndexOf(e.Info.Animation);
		int index = num;
		if (double.TryParse((string)e.Info.Value, out var result))
		{
			UpdateDoubleAnimationValue(e.Info.Animation, e.Info.KeyframeIndex, result);
			UpdateTimelineValue(e.Info.KeyframeIndex, index, e.Info.Value);
			_parent.UpdateParentProperty();
		}
		if (_popup != null)
		{
			_popup.PopupClosed -= AnimationDoubleValueEditorClosed;
			_popup.ClosePopup();
			_popup = null;
		}
	}

	private void AnimationDoubleValueEditorEscape(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		if (_popup != null)
		{
			_popup.PopupClosed -= AnimationDoubleValueEditorClosed;
			_popup.ClosePopup();
			_popup = null;
		}
	}

	private void AnimationDoubleValueEditorDeleteKeyFrame(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		int num = ((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).IndexOf(e.Info.Animation);
		int index = num;
		DoubleAnimationUsingKeyFrames val = (DoubleAnimationUsingKeyFrames)e.Info.Animation;
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).RemoveAt(e.Info.KeyframeIndex);
		TimelineData timelineData = new TimelineData();
		timelineData.SupportsKeyFrames = _timelines[index].SupportsKeyFrames;
		timelineData.DesiredHeight = _timelines[index].DesiredHeight;
		timelineData.KeyFrames = new Collection<TimelineKeyFrameData>(_timelines[index].KeyFrames);
		timelineData.KeyFrames.RemoveAt(e.Info.KeyframeIndex);
		_timelines[num] = timelineData;
		_parent.UpdateParentProperty();
		if (_popup != null)
		{
			_popup.PopupClosed -= AnimationDoubleValueEditorClosed;
			_popup.ClosePopup();
			_popup = null;
		}
	}

	private void EditColorValue(UserControl parent, ThumbSelectedInfo info, UIElement thumb, bool displayDeleteButton)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)parent);
		AnimationColorValueEditor animationColorValueEditor = new AnimationColorValueEditor(info, displayDeleteButton);
		animationColorValueEditor.ValueCapture += AnimationColorValueEditorCapture;
		animationColorValueEditor.DeleteKeyFrame += AnimationColorValueEditorDeleteKeyFrame;
		((UIElement)animationColorValueEditor).Measure(new Size(double.MaxValue, double.MaxValue));
		_editor = animationColorValueEditor;
		_popup = editSite.ShowPopup((UIElement)(object)animationColorValueEditor, thumb, Placement.AboveCenter);
		_popup.PopupClosed += AnimationColorValueEditorClosed;
	}

	private void AnimationColorValueEditorCapture(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		string propertyName = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(e.Info.Animation).Path);
		Brush value = (Brush)CaptureValue(_selectedElement, propertyName);
		Color colorFromBrush = GetColorFromBrush(value);
		((AnimationColorValueEditor)sender).UpdateValue(colorFromBrush);
	}

	private void AnimationColorValueEditorClosed(object sender, EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		AnimationColorValueEditor animationColorValueEditor = (AnimationColorValueEditor)_editor;
		int num = ((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).IndexOf(animationColorValueEditor.Info.Animation);
		int index = num;
		UpdateColorAnimationValue(animationColorValueEditor.Info.Animation, animationColorValueEditor.Info.KeyframeIndex, (Color)animationColorValueEditor.Info.Value);
		UpdateTimelineValue(animationColorValueEditor.Info.KeyframeIndex, index, animationColorValueEditor.Info.Value);
		_parent.UpdateParentProperty();
		_popup.PopupClosed -= AnimationColorValueEditorClosed;
		_popup = null;
	}

	private void AnimationColorValueEditorDeleteKeyFrame(object sender, AnimationKeyFrameValueEditorEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		int num = ((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).IndexOf(e.Info.Animation);
		int index = num;
		ColorAnimationUsingKeyFrames val = (ColorAnimationUsingKeyFrames)e.Info.Animation;
		((PresentationFrameworkCollection<ColorKeyFrame>)(object)val.KeyFrames).RemoveAt(e.Info.KeyframeIndex);
		TimelineData timelineData = new TimelineData();
		timelineData.SupportsKeyFrames = _timelines[index].SupportsKeyFrames;
		timelineData.DesiredHeight = _timelines[index].DesiredHeight;
		timelineData.KeyFrames = new Collection<TimelineKeyFrameData>(_timelines[index].KeyFrames);
		timelineData.KeyFrames.RemoveAt(e.Info.KeyframeIndex);
		_timelines[num] = timelineData;
		_parent.UpdateParentProperty();
		if (_popup != null)
		{
			_popup.PopupClosed -= AnimationColorValueEditorClosed;
			_popup.ClosePopup();
			_popup = null;
		}
	}

	private void UpdateDoubleAnimationValue(Timeline animation, int keyFrameIndex, double value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (animation is DoubleAnimation)
		{
			if (keyFrameIndex == 0)
			{
				((DoubleAnimation)animation).From = value;
			}
			else
			{
				((DoubleAnimation)animation).To = value;
			}
		}
		else
		{
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)((DoubleAnimationUsingKeyFrames)animation).KeyFrames)[keyFrameIndex].Value = value;
		}
	}

	private void UpdateColorAnimationValue(Timeline animation, int keyFrameIndex, Color value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (animation is ColorAnimation)
		{
			if (keyFrameIndex == 0)
			{
				((ColorAnimation)animation).From = value;
			}
			else
			{
				((ColorAnimation)animation).To = value;
			}
		}
		else
		{
			((PresentationFrameworkCollection<ColorKeyFrame>)(object)((ColorAnimationUsingKeyFrames)animation).KeyFrames)[keyFrameIndex].Value = value;
		}
	}

	private void UpdateTimelineValue(int keyFrameIndex, int index, object value)
	{
		TimelineData timelineData = _timelines[index];
		TimelineKeyFrameData value2 = new TimelineKeyFrameData(timelineData.KeyFrames[keyFrameIndex].Time, value);
		TimelineData timelineData2 = new TimelineData();
		timelineData2.DesiredHeight = timelineData.DesiredHeight;
		timelineData2.SupportsKeyFrames = timelineData.SupportsKeyFrames;
		timelineData2.KeyFrames = new Collection<TimelineKeyFrameData>(timelineData.KeyFrames);
		timelineData2.KeyFrames[keyFrameIndex] = value2;
		_timelines[index] = timelineData2;
	}

	public static object CaptureValue(FrameworkElement selectedElement, string propertyName)
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
		object result = null;
		if (!propertyName.Contains("."))
		{
			result = ((!AnimationSpecialProperties.IsSpecialProperty(propertyName)) ? xamlElement.GetValueProperty(new PropertyIdentifier(propertyName)) : AnimationSpecialProperties.GetSpecialPropertyValue(selectedElement, propertyName));
		}
		else
		{
			for (DependencyObject val = (DependencyObject)(object)selectedElement; val != null; val = VisualTreeWalker.GetParent(val))
			{
				string[] array = propertyName.Split(new char[1] { '.' });
				BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
				FieldInfo[] fields = ((object)val).GetType().GetFields(bindingAttr);
				Type type = null;
				FieldInfo[] array2 = fields;
				foreach (FieldInfo fieldInfo in array2)
				{
					if (fieldInfo.Name == array[1] + "Property")
					{
						type = fieldInfo.DeclaringType;
						break;
					}
				}
				if ((object)type != null)
				{
					result = xamlElement.GetValueProperty(new PropertyIdentifier(array[1], type));
					break;
				}
			}
		}
		return result;
	}

	public static Color GetColorFromBrush(object value)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (value is SolidColorBrush)
		{
			return ((SolidColorBrush)value).Color;
		}
		if (value is LinearGradientBrush)
		{
			return ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)(LinearGradientBrush)value).GradientStops)[0].Color;
		}
		if (value is RadialGradientBrush)
		{
			return ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)(RadialGradientBrush)value).GradientStops)[0].Color;
		}
		return Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}
}
