using System.Collections.Generic;
using System.Windows;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal interface IAnimationPropertiesPropertyUIInteractorTarget
{
	AnimationsContainer AnimationProperties { get; set; }

	FrameworkElement SelectedItem { get; }

	void AddAnimation(GenericAnimation animation);

	DictionaryModelElement GetResourceDictionary();

	void RemoveAnimation(GenericAnimation animation);

	List<GenericAnimation> CreateCollectionForEditing(AnimationsContainer animationProperties);
}
