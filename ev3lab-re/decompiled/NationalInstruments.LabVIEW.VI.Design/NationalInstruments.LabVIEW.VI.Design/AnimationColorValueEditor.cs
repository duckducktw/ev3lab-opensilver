using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.Designer.Internal;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class AnimationColorValueEditor : UserControl, IAnimationColorValueEditorInteractorTarget
{
	private ThumbSelectedInfo _info;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _valueCapture;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _deleteKeyFrame;

	private AnimationColorValueEditorInteractor _interactor;






	public ThumbSelectedInfo Info => _info;

	public event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueCapture
	{
		add
		{
			_valueCapture = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Combine(_valueCapture, value);
		}
		remove
		{
			_valueCapture = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Remove(_valueCapture, value);
		}
	}

	public event EventHandler<AnimationKeyFrameValueEditorEventArgs> DeleteKeyFrame
	{
		add
		{
			_deleteKeyFrame = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Combine(_deleteKeyFrame, value);
		}
		remove
		{
			_deleteKeyFrame = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Remove(_deleteKeyFrame, value);
		}
	}

	public AnimationColorValueEditor(ThumbSelectedInfo info, bool displayDeleteButton)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		_info = info;
		Binding val = new Binding("Value");
		val.Source = _info;
		val.Mode = (BindingMode)3;
		((FrameworkElement)ColorPicker).SetBinding(ColorPicker.ColorProperty, val);
		_interactor = new AnimationColorValueEditorInteractor(this);
		if (!displayDeleteButton)
		{
			((UIElement)Delete).Visibility = (Visibility)1;
		}
	}

	private void CaptureClick(object sender, RoutedEventArgs e)
	{
		_interactor.CaptureClick(_valueCapture);
	}

	private void DeleteClick(object sender, RoutedEventArgs e)
	{
		_interactor.DeleteClick(_deleteKeyFrame);
	}

	public void UpdateValue(Color value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_info.Value = value;
	}

}
