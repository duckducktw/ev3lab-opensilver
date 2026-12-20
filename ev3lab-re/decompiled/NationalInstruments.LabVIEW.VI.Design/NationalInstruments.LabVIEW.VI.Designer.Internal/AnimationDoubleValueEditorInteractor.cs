using System;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal class AnimationDoubleValueEditorInteractor
{
	private IAnimationDoubleValueEditorInteractorTarget _parent;

	public AnimationDoubleValueEditorInteractor(IAnimationDoubleValueEditorInteractorTarget parent)
	{
		_parent = parent;
	}

	public void CaptureClick(EventHandler<AnimationKeyFrameValueEditorEventArgs> valueCapture)
	{
		if (valueCapture != null)
		{
			AnimationKeyFrameValueEditorEventArgs e = new AnimationKeyFrameValueEditorEventArgs();
			e.Info = _parent.Info;
			valueCapture(_parent, e);
		}
	}

	public void DeleteClick(EventHandler<AnimationKeyFrameValueEditorEventArgs> deleteKeyFrame)
	{
		if (deleteKeyFrame != null)
		{
			AnimationKeyFrameValueEditorEventArgs e = new AnimationKeyFrameValueEditorEventArgs();
			e.Info = _parent.Info;
			deleteKeyFrame(_parent, e);
		}
	}

	public void ValueKeyUp(Key key, EventHandler<AnimationKeyFrameValueEditorEventArgs> valueComplete, EventHandler<AnimationKeyFrameValueEditorEventArgs> valueEscape, string originalValue, TextBox value, ref ThumbSelectedInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if ((int)key == 3)
		{
			info.Value = value.Text;
			if (valueComplete != null)
			{
				AnimationKeyFrameValueEditorEventArgs e = new AnimationKeyFrameValueEditorEventArgs();
				e.Info = info;
				valueComplete(_parent, e);
			}
		}
		else if ((int)key == 8)
		{
			if (valueEscape != null)
			{
				info.Value = originalValue;
				AnimationKeyFrameValueEditorEventArgs e2 = new AnimationKeyFrameValueEditorEventArgs();
				e2.Info = info;
				valueEscape(_parent, e2);
			}
		}
	}
}
