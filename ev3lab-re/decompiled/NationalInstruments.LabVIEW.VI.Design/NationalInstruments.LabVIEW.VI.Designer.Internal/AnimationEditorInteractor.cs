using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Controls;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal class AnimationEditorInteractor
{
	private IAnimationEditorInteractorTarget _parent;

	public AnimationEditorInteractor(IAnimationEditorInteractorTarget parent)
	{
		_parent = parent;
	}

	internal void TimelineDataChanged(int timelineIndex, TimelineData newRange)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		if (timelineIndex < 0 || timelineIndex >= ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_parent.PropertyList).Children).Count)
		{
			return;
		}
		string propertyName = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex]).Path);
		((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex].BeginTime = new TimeSpan(0, 0, 0, 0, newRange.KeyFrames[0].Time);
		((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex].Duration = (new TimeSpan(0, 0, 0, 0, newRange.KeyFrames[newRange.KeyFrames.Count - 1].Time - newRange.KeyFrames[0].Time));
		if (((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex] is DoubleAnimationUsingKeyFrames)
		{
			DoubleAnimationUsingKeyFrames val = (DoubleAnimationUsingKeyFrames)((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex];
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Clear();
			for (int i = 0; i < newRange.KeyFrames.Count; i++)
			{
				LinearDoubleKeyFrame val2 = new LinearDoubleKeyFrame();
				((DoubleKeyFrame)val2).KeyTime = (new TimeSpan(0, 0, 0, 0, newRange.KeyFrames[i].Time - newRange.KeyFrames[0].Time));
				((DoubleKeyFrame)val2).Value = 0.0;
				if (newRange.KeyFrames[i].Value != null)
				{
					if (double.TryParse((string)newRange.KeyFrames[i].Value, out var result))
					{
						((DoubleKeyFrame)val2).Value = result;
					}
				}
				else
				{
					((DoubleKeyFrame)val2).Value = (double)AnimationValueEditor.CaptureValue(_parent.SelectedElement, propertyName);
				}
				((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val2);
			}
		}
		else if (((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex] is ColorAnimationUsingKeyFrames)
		{
			ColorAnimationUsingKeyFrames val3 = (ColorAnimationUsingKeyFrames)((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)[timelineIndex];
			((PresentationFrameworkCollection<ColorKeyFrame>)(object)val3.KeyFrames).Clear();
			for (int j = 0; j < newRange.KeyFrames.Count; j++)
			{
				LinearColorKeyFrame val4 = new LinearColorKeyFrame();
				((ColorKeyFrame)val4).KeyTime = (new TimeSpan(0, 0, 0, 0, newRange.KeyFrames[j].Time - newRange.KeyFrames[0].Time));
				((ColorKeyFrame)val4).Value = Colors.Black;
				if (newRange.KeyFrames[j].Value != null)
				{
					((ColorKeyFrame)val4).Value = (Color)newRange.KeyFrames[j].Value;
				}
				else
				{
					Brush value = (Brush)AnimationValueEditor.CaptureValue(_parent.SelectedElement, propertyName);
					((ColorKeyFrame)val4).Value = AnimationValueEditor.GetColorFromBrush(value);
				}
				((PresentationFrameworkCollection<ColorKeyFrame>)(object)val3.KeyFrames).Add((ColorKeyFrame)(object)val4);
			}
		}
		_parent.UpdateParentProperty();
	}

	internal void OnStartClick()
	{
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)_parent.SelectedElement);
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_parent.SelectedElement);
		GenericAnimation genericAnimation = (GenericAnimation)_parent.DataContext;
		Timeline[] array = new Timeline[((PresentationFrameworkCollection<Timeline>)(object)genericAnimation.Storyboard.Children).Count];
		int num = 0;
		foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)genericAnimation.Storyboard.Children)
		{
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (array[i] == null)
				{
					continue;
				}
				string path = Storyboard.GetTargetProperty(array[i]).Path;
				string path2 = Storyboard.GetTargetProperty(item).Path;
				if (path == path2)
				{
					flag = true;
					if (item.BeginTime.GetValueOrDefault().TotalMilliseconds < array[i].BeginTime.GetValueOrDefault().TotalMilliseconds)
					{
						array[i] = item;
					}
					break;
				}
			}
			if (!flag)
			{
				array[num++] = item;
			}
		}
		for (int j = 0; j < num; j++)
		{
			string path3 = Storyboard.GetTargetProperty(array[j]).Path;
			_parent.SetProperty(xamlElement, path3, _parent.GetFromValue(array[j]));
		}
		selectionTool.SelectItem(_parent.SelectedElement, deselectOthers: false);
	}

	internal void OnEndClick()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)_parent.SelectedElement);
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_parent.SelectedElement);
		GenericAnimation genericAnimation = (GenericAnimation)_parent.DataContext;
		Timeline[] array = new Timeline[((PresentationFrameworkCollection<Timeline>)(object)genericAnimation.Storyboard.Children).Count];
		int num = 0;
		foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)genericAnimation.Storyboard.Children)
		{
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (array[i] == null)
				{
					continue;
				}
				string path = Storyboard.GetTargetProperty(array[i]).Path;
				string path2 = Storyboard.GetTargetProperty(item).Path;
				if (path == path2)
				{
					flag = true;
					double totalMilliseconds = array[i].BeginTime.GetValueOrDefault().TotalMilliseconds;
					Duration duration = array[i].Duration;
					double num2 = totalMilliseconds + duration.TimeSpan.TotalMilliseconds;
					double totalMilliseconds2 = item.BeginTime.GetValueOrDefault().TotalMilliseconds;
					Duration duration2 = item.Duration;
					double num3 = totalMilliseconds2 + duration2.TimeSpan.TotalMilliseconds;
					if (num3 > num2)
					{
						array[i] = item;
					}
					break;
				}
			}
			if (!flag)
			{
				array[num++] = item;
			}
		}
		for (int j = 0; j < num; j++)
		{
			string path3 = Storyboard.GetTargetProperty(array[j]).Path;
			_parent.SetProperty(xamlElement, path3, _parent.GetToValue(array[j]));
		}
		selectionTool.SelectItem(_parent.SelectedElement, deselectOthers: false);
	}

	internal void OnComboBoxSelectionChanged(ComboBox comboBox, string propertyName)
	{
		FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_parent.SelectedElement);
		IEnumerable<PropertyEntry> propertiesNoAnimations = frontPanelModelElement.GetPropertiesNoAnimations();
		PropertyEntry propertyEntry = propertiesNoAnimations.FirstOrDefault((PropertyEntry prop) => prop.PropertyName == propertyName);
		if ((propertyEntry != null && (object)propertyEntry.PropertyType == typeof(double)) || Enumerable.Contains(AnimationSpecialProperties.SpecialPropertyNames, propertyName))
		{
			_parent.SetupDoubleAnimation(propertyName, frontPanelModelElement.Name.ToString());
		}
		else
		{
			_parent.SetupColorAnimation(propertyName, frontPanelModelElement.Name.ToString());
		}
		_parent.Dispatcher.BeginInvoke((Action)(() =>
		{
			((Selector)comboBox).SelectedIndex = 0;
			((Selector)comboBox).SelectedItem = _parent.PropertyNameList[0];
		}));
	}

	internal void OnDeleteProperty(Divelements.SandRibbon.Button deleteButton)
	{
		FrameworkElement val = _parent.ButtonLookup[(FrameworkElement)(object)deleteButton];
		int num = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_parent.PropertyList).Children).IndexOf((UIElement)(object)val);
		int num2 = num;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_parent.PropertyList).Children).RemoveAt(num);
		_parent.Timelines.RemoveAt(num2);
		_parent.TimelineThumbSelections.RemoveAt(num2);
		((PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children).RemoveAt(num2);
		_parent.UpdateParentProperty();
		_parent.ButtonLookup.Remove((FrameworkElement)(object)deleteButton);
		_parent.UpdatePropertyList(_parent.SelectedElement);
		if (_parent.Storyboard == null || _parent.Storyboard.Children == null)
		{
			return;
		}
		foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)_parent.Storyboard.Children)
		{
			string propName = _parent.AddPropertyItem(item);
			_parent.RemoveProperty(propName);
		}
	}
}
