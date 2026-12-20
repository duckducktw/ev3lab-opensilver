using System;
using NationalInstruments.LabVIEW.VI.Design;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal class AnimationColorValueEditorInteractor
{
	private IAnimationColorValueEditorInteractorTarget _parent;

	public AnimationColorValueEditorInteractor(IAnimationColorValueEditorInteractorTarget parent)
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
}
