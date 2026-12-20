using System;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.Design;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal interface IAnimationColorValueEditorInteractorTarget
{
	ThumbSelectedInfo Info { get; }

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> ValueCapture;

	event EventHandler<AnimationKeyFrameValueEditorEventArgs> DeleteKeyFrame;

	void UpdateValue(Color value);
}
