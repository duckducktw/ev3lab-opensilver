using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(IntensityGraph))]
public class IntensityGraphRibbonContent : IProvideRibbonContent
{
	private IntensityGraphAxesSelectionRibbonGroup _graphAxisSelectionGroup;

	private IntensityGraphAxisConfigureRibbonGroup _graphAxisConfigureGroup;

	private IntensityGraphColorScaleSelectionRibbonGroup _graphColorScaleSelectionGroup;

	private IntensityGraphColorScaleDeleteRibbonGroup _graphColorScaleDeleteGroup;

	private IntensityGraphColorScaleConfigureRibbonGroup _graphColorScaleConfigureGroup;

	private IntensityGraphColorScaleHighLowRibbonGroup _graphColorScaleHighLowGroup;

	private IntensityGraphColorScaleAutoScaleRibbonGroup _graphColorScaleAutoScaleGroup;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<IntensityGraph> source = elements.Select((IDesignerItem item) => item.View).OfType<IntensityGraph>();
		if (source.Count() == 1)
		{
			XamlElement xamlElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)source.First()) as XamlElement;
			IntensityGraphAxisSelectionObject intensityGraphAxisSelectionObject = new IntensityGraphAxisSelectionObject(xamlElement);
			if (_graphAxisSelectionGroup == null)
			{
				_graphAxisSelectionGroup = new IntensityGraphAxesSelectionRibbonGroup(intensityGraphAxisSelectionObject);
			}
			else
			{
				_graphAxisSelectionGroup.IntensityGraphAxisSelectionObject = intensityGraphAxisSelectionObject;
			}
			if (_graphAxisConfigureGroup == null)
			{
				_graphAxisConfigureGroup = new IntensityGraphAxisConfigureRibbonGroup(intensityGraphAxisSelectionObject);
			}
			else
			{
				_graphAxisConfigureGroup.IntensityGraphAxisSelectionObject = intensityGraphAxisSelectionObject;
			}
			ColorScaleModelElement element = xamlElement.GetReferenceProperty(new PropertyIdentifier("ColorDataScale"), createIfNotExists: true) as ColorScaleModelElement;
			IntensityGraphColorScaleViewModel intensityGraphColorScaleViewModel = new IntensityGraphColorScaleViewModel(element);
			if (_graphColorScaleSelectionGroup == null)
			{
				_graphColorScaleSelectionGroup = new IntensityGraphColorScaleSelectionRibbonGroup(xamlElement, intensityGraphColorScaleViewModel);
			}
			else
			{
				_graphColorScaleSelectionGroup.ColorScaleModel = intensityGraphColorScaleViewModel;
				_graphColorScaleSelectionGroup.IntensityGraphModel = xamlElement;
			}
			if (_graphColorScaleDeleteGroup == null)
			{
				_graphColorScaleDeleteGroup = new IntensityGraphColorScaleDeleteRibbonGroup(xamlElement, intensityGraphColorScaleViewModel);
			}
			else
			{
				_graphColorScaleDeleteGroup.IntensityGraphModel = xamlElement;
			}
			((FrameworkElement)_graphColorScaleDeleteGroup).DataContext = intensityGraphColorScaleViewModel;
			if (_graphColorScaleConfigureGroup == null)
			{
				_graphColorScaleConfigureGroup = new IntensityGraphColorScaleConfigureRibbonGroup(xamlElement, intensityGraphColorScaleViewModel);
			}
			else
			{
				_graphColorScaleConfigureGroup.IntensityGraphModel = xamlElement;
				_graphColorScaleConfigureGroup.ColorScaleModel = intensityGraphColorScaleViewModel;
			}
			if (_graphColorScaleHighLowGroup == null)
			{
				_graphColorScaleHighLowGroup = new IntensityGraphColorScaleHighLowRibbonGroup(xamlElement, intensityGraphColorScaleViewModel);
			}
			else
			{
				_graphColorScaleHighLowGroup.IntensityGraphModel = xamlElement;
				_graphColorScaleHighLowGroup.ColorScaleModel = intensityGraphColorScaleViewModel;
			}
			if (_graphColorScaleAutoScaleGroup == null)
			{
				_graphColorScaleAutoScaleGroup = new IntensityGraphColorScaleAutoScaleRibbonGroup(xamlElement, intensityGraphColorScaleViewModel);
			}
			else
			{
				_graphColorScaleAutoScaleGroup.IntensityGraphModel = xamlElement;
			}
			((FrameworkElement)_graphColorScaleAutoScaleGroup).DataContext = intensityGraphColorScaleViewModel;
			return new Control[7]
			{
				(Control)_graphAxisSelectionGroup,
				(Control)_graphAxisConfigureGroup,
				(Control)_graphColorScaleSelectionGroup,
				(Control)_graphColorScaleDeleteGroup,
				(Control)_graphColorScaleConfigureGroup,
				(Control)_graphColorScaleHighLowGroup,
				(Control)_graphColorScaleAutoScaleGroup
			};
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "IntensityGraphSelectionContext" };
	}
}
