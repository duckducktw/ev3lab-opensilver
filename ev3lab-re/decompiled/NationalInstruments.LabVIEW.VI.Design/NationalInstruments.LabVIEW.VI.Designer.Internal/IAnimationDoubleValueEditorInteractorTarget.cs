using System;
using NationalInstruments.LabVIEW.VI.Design;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal interface IAnimationDoubleValueEditorInteractorTarget
{
	ThumbSelectedInfo Info { get; }

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueCapture;

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> DeleteKeyFrame;

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueComplete;

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueEscape;

	string GetValueText();

	void SetFocus();

	void UpdateValue(string value);
}
