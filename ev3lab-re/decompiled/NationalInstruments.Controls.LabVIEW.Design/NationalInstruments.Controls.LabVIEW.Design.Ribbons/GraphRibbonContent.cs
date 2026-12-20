using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(Graph))]
public class GraphRibbonContent : IProvideRibbonContent
{
	private GraphAxesConfigureRibbonGroup _graphAxesConfigureGroup;

	private GraphAxesSelectionRibbonGroup _graphAxesSelectionGroup;

	private GraphAxesStyleRibbonGroup _graphAxesStyleGroup;

	private GraphAxesDeleteRibbonGroup _graphAxesDeleteGroup;

	private GraphPlotsSelectionRibbonGroup _graphPlotsSelectionGroup;

	private GraphPlotsConfigureRibbonGroup _graphPlotsConfigureGroup;

	private GraphPlotsStyleRibbonGroup _graphPlotsStyleGroup;

	private GraphPlotsPreviewRibbonGroup _graphPlotsPreviewGroup;

	private GraphPlotsDeleteRibbonGroup _graphPlotsDeleteGroup;

	private GraphCursorsSelectionRibbonGroup _graphCursorsSelectionGroup;

	private GraphCursorsConfigureRibbonGroup _graphCursorsConfigureGroup;

	private GraphCursorsStyleRibbonGroup _graphCursorsStyleGroup;

	private GraphCursorsDeleteRibbonGroup _graphCursorsDeleteGroup;

	private GraphRibbonGroup _graphRibbonGroup;

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<Graph> source = elements.Select((IDesignerItem item) => item.View).OfType<Graph>();
		if (source.Count() == 1)
		{
			Graph visualElement = source.First();
			GraphModelElement graphModelElement = (GraphModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
			GraphAxesViewModel graphAxesViewModel = new GraphAxesViewModel(graphModelElement);
			GraphPlotsViewModel graphPlotsViewModel = new GraphPlotsViewModel(graphModelElement, graphAxesViewModel);
			GraphCursorsViewModel graphCursorsViewModel = new GraphCursorsViewModel(graphModelElement);
			new GraphViewModelWrapper(graphAxesViewModel);
			if (_graphAxesConfigureGroup == null)
			{
				_graphAxesConfigureGroup = new GraphAxesConfigureRibbonGroup(graphModelElement);
			}
			else
			{
				_graphAxesConfigureGroup.GraphModel = graphModelElement;
			}
			((FrameworkElement)_graphAxesConfigureGroup).DataContext = graphAxesViewModel;
			if (_graphAxesSelectionGroup == null)
			{
				_graphAxesSelectionGroup = new GraphAxesSelectionRibbonGroup(graphAxesViewModel);
			}
			else
			{
				_graphAxesSelectionGroup.GraphAxesViewModel = graphAxesViewModel;
			}
			if (_graphAxesStyleGroup == null)
			{
				_graphAxesStyleGroup = new GraphAxesStyleRibbonGroup(graphModelElement);
			}
			else
			{
				_graphAxesStyleGroup.GraphModel = graphModelElement;
			}
			((FrameworkElement)_graphAxesStyleGroup).DataContext = graphAxesViewModel;
			if (_graphAxesDeleteGroup == null)
			{
				_graphAxesDeleteGroup = new GraphAxesDeleteRibbonGroup();
			}
			((FrameworkElement)_graphAxesDeleteGroup).DataContext = graphAxesViewModel;
			if (_graphPlotsSelectionGroup == null)
			{
				_graphPlotsSelectionGroup = new GraphPlotsSelectionRibbonGroup(graphPlotsViewModel);
			}
			else
			{
				_graphPlotsSelectionGroup.GraphPlotsViewModel = graphPlotsViewModel;
			}
			if (_graphPlotsConfigureGroup == null)
			{
				_graphPlotsConfigureGroup = new GraphPlotsConfigureRibbonGroup(graphModelElement, graphPlotsViewModel);
			}
			else
			{
				_graphPlotsConfigureGroup.GraphModel = graphModelElement;
				_graphPlotsConfigureGroup.PlotsViewModel = graphPlotsViewModel;
			}
			if (_graphPlotsStyleGroup == null)
			{
				_graphPlotsStyleGroup = new GraphPlotsStyleRibbonGroup(graphModelElement, graphPlotsViewModel);
			}
			else
			{
				_graphPlotsStyleGroup.GraphModel = graphModelElement;
				_graphPlotsStyleGroup.GraphPlotsViewModel = graphPlotsViewModel;
			}
			if (_graphPlotsPreviewGroup == null)
			{
				_graphPlotsPreviewGroup = new GraphPlotsPreviewRibbonGroup(graphPlotsViewModel);
			}
			else
			{
				_graphPlotsPreviewGroup.GraphPlotsViewModel = graphPlotsViewModel;
			}
			if (_graphPlotsDeleteGroup == null)
			{
				_graphPlotsDeleteGroup = new GraphPlotsDeleteRibbonGroup();
			}
			((FrameworkElement)_graphPlotsDeleteGroup).DataContext = graphPlotsViewModel;
			if (_graphCursorsSelectionGroup == null)
			{
				_graphCursorsSelectionGroup = new GraphCursorsSelectionRibbonGroup(graphCursorsViewModel);
			}
			else
			{
				_graphCursorsSelectionGroup.GraphCursorsViewModel = graphCursorsViewModel;
			}
			if (_graphCursorsConfigureGroup == null)
			{
				_graphCursorsConfigureGroup = new GraphCursorsConfigureRibbonGroup(graphModelElement);
			}
			else
			{
				_graphCursorsConfigureGroup.GraphModel = graphModelElement;
			}
			((FrameworkElement)_graphCursorsConfigureGroup).DataContext = graphCursorsViewModel;
			if (_graphCursorsStyleGroup == null)
			{
				_graphCursorsStyleGroup = new GraphCursorsStyleRibbonGroup(graphModelElement, graphCursorsViewModel);
			}
			else
			{
				_graphCursorsStyleGroup.GraphModel = graphModelElement;
				_graphCursorsStyleGroup.GraphCursorsViewModel = graphCursorsViewModel;
			}
			if (_graphCursorsDeleteGroup == null)
			{
				_graphCursorsDeleteGroup = new GraphCursorsDeleteRibbonGroup(graphCursorsViewModel);
			}
			else
			{
				_graphCursorsDeleteGroup.CursorsViewModel = graphCursorsViewModel;
			}
			((FrameworkElement)_graphCursorsDeleteGroup).DataContext = graphCursorsViewModel;
			if (_graphRibbonGroup == null)
			{
				_graphRibbonGroup = new GraphRibbonGroup(graphModelElement);
			}
			else
			{
				_graphRibbonGroup.GraphModel = graphModelElement;
			}
			return new Control[14]
			{
				(Control)_graphAxesSelectionGroup,
				(Control)_graphAxesDeleteGroup,
				(Control)_graphAxesConfigureGroup,
				(Control)_graphAxesStyleGroup,
				(Control)_graphPlotsSelectionGroup,
				(Control)_graphPlotsDeleteGroup,
				(Control)_graphPlotsConfigureGroup,
				(Control)_graphPlotsStyleGroup,
				(Control)_graphPlotsPreviewGroup,
				(Control)_graphCursorsSelectionGroup,
				(Control)_graphCursorsDeleteGroup,
				(Control)_graphCursorsConfigureGroup,
				(Control)_graphCursorsStyleGroup,
				(Control)_graphRibbonGroup
			};
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		if (elements.OfType<Graph>().Count() == 1)
		{
			return new string[1] { "GraphSelectionContext" };
		}
		return null;
	}
}
