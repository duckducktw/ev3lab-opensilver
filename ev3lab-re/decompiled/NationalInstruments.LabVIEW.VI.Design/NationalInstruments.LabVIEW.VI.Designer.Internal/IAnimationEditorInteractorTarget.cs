using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NationalInstruments.Controls;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal interface IAnimationEditorInteractorTarget
{
	FrameworkElement SelectedElement { get; }

	object DataContext { get; set; }

	Storyboard Storyboard { get; set; }

	List<string> PropertyNameList { get; }

	Dictionary<FrameworkElement, FrameworkElement> ButtonLookup { get; }

	ObservableCollection<TimelineData> Timelines { get; }

	List<ThumbSelectedInfo> TimelineThumbSelections { get; }

	StackPanel PropertyList { get; }

	Dispatcher Dispatcher { get; }

	void SetProperty(XamlElement xamlElement, string propertyNameIn, object value);

	object GetToValue(Timeline animation);

	void SetupDoubleAnimation(string propertyName, string targetName);

	void SetupColorAnimation(string propertyName, string targetName);

	void UpdateParentProperty();

	void UpdatePropertyList(FrameworkElement frameworkElement);

	string AddPropertyItem(Timeline animation);

	void RemoveProperty(string propName);

	object GetFromValue(Timeline animation);
}
