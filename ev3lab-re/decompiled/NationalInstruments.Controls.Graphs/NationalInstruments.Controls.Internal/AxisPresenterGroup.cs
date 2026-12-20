using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;

namespace NationalInstruments.Controls.Internal;

internal sealed class AxisPresenterGroup
{
	private static ulong _uniqueNumber;

	public ScalePresenter NearPresenter { get; private set; }

	public ScalePresenter FarPresenter { get; private set; }

	public EdgeDefinition FarEdgeDefinition { get; private set; }

	public EdgeDefinition NearEdgeDefinition { get; private set; }

	public AxisPresenterGroup(IScale axis, Graph owner, RegionPanel root)
	{
		ScalePresenter scalePresenter = new ScalePresenter
		{
			Scale = axis,
			Owner = (Control)(object)owner
		};
		((Panel)scalePresenter).Background = (Brush)(object)Brushes.Transparent;
		NearPresenter = scalePresenter;
		ScalePresenter scalePresenter2 = new ScalePresenter
		{
			Scale = axis,
			Owner = (Control)(object)owner
		};
		((Panel)scalePresenter2).Background = (Brush)(object)Brushes.Transparent;
		FarPresenter = scalePresenter2;
		EdgeDefinition edgeDefinition = new EdgeDefinition();
		((FrameworkElement)edgeDefinition).Name = GenerateUniqueName();
		NearEdgeDefinition = edgeDefinition;
		EdgeDefinition edgeDefinition2 = new EdgeDefinition();
		((FrameworkElement)edgeDefinition2).Name = GenerateUniqueName();
		FarEdgeDefinition = edgeDefinition2;
		RegionPanel.SetRegion((UIElement)(object)NearPresenter, ((FrameworkElement)NearEdgeDefinition).Name);
		RegionPanel.SetRegion((UIElement)(object)FarPresenter, ((FrameworkElement)FarEdgeDefinition).Name);
		Graph.SetTargetLocation(NearPresenter, RelativeLocation.Near);
		Graph.SetTargetLocation(FarPresenter, RelativeLocation.Far);
		Move(null, root);
	}

	public void Move(RegionPanel oldRoot, RegionPanel newRoot)
	{
		if (oldRoot != null)
		{
			oldRoot.RegionChildren.Remove(FarPresenter);
			oldRoot.RegionChildren.Remove(NearPresenter);
			oldRoot.LayoutDefinitions.Remove(FarEdgeDefinition);
			oldRoot.LayoutDefinitions.Remove(NearEdgeDefinition);
		}
		if (newRoot != null)
		{
			newRoot.LayoutDefinitions.Add(NearEdgeDefinition);
			newRoot.LayoutDefinitions.Add(FarEdgeDefinition);
			newRoot.RegionChildren.Add(NearPresenter);
			newRoot.RegionChildren.Add(FarPresenter);
		}
	}

	public void Clean(RegionPanel root)
	{
		Move(root, null);
	}

	private static string GenerateUniqueName()
	{
		return "EdgeDefinition" + _uniqueNumber++;
	}
}
