using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.LabVIEW.VI.Designer.Internal;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class AnimationDoubleValueEditor : UserControl, IAnimationDoubleValueEditorInteractorTarget
{
	private string _originalValue;

	private ThumbSelectedInfo _info;

	private AnimationDoubleValueEditorInteractor _interactor;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _valueCapture;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _deleteKeyFrame;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _valueComplete;

	private EventHandler<AnimationKeyFrameValueEditorEventArgs> _valueEscape;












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

	public event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueComplete
	{
		add
		{
			_valueComplete = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Combine(_valueComplete, value);
		}
		remove
		{
			_valueComplete = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Remove(_valueComplete, value);
		}
	}

	public event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueEscape
	{
		add
		{
			_valueEscape = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Combine(_valueEscape, value);
		}
		remove
		{
			_valueEscape = (EventHandler<AnimationKeyFrameValueEditorEventArgs>)Delegate.Remove(_valueEscape, value);
		}
	}

	public AnimationDoubleValueEditor(ThumbSelectedInfo info, bool displayDeleteButton)
	{
		InitializeComponent();
		_info = info;
		((FrameworkElement)this).DataContext = _info;
		_originalValue = (string)info.Value;
		_interactor = new AnimationDoubleValueEditorInteractor(this);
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

	private void ValueKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_interactor.ValueKeyUp(e.Key, _valueComplete, _valueEscape, _originalValue, Value, ref _info);
	}

	public void UpdateValue(string value)
	{
		_info.Value = value;
	}

	public void SetFocus()
	{
		Value.SelectAll();
		((Control)Value).Focus();
	}

	public string GetValueText()
	{
		return Value.Text;
	}

}
