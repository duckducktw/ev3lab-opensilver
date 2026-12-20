using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<GraphEditInteraction>))]
public abstract class GraphEditInteraction : GraphInteraction
{
	private sealed class EditWaveformInteraction : GraphEditInteraction
	{
		public static readonly EditWaveformInteraction Instance = new EditWaveformInteraction();

		public override string Name => "EditWaveform";

		public override GraphInteractionTrigger Trigger => GraphInteractionTrigger.MouseDown | GraphInteractionTrigger.MouseMove;

		protected override InputData CreateInputData()
		{
			return new WaveformInputData();
		}

		public override bool AcceptsModifier(ModifierKeys modifiers)
		{
			return false;
		}
	}

	public static GraphEditInteraction EditWaveform => EditWaveformInteraction.Instance;

	public override Type UnderlyingType => typeof(GraphEditInteraction);

	public override void Execute(Graph graph, GraphInteractionArgs args)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		graph.GuardParam("graph").NotNull();
		graph.GuardParam("graph").Satisfies(CommonExtensions.IsAssignableTo(((object)graph).GetType(), typeof(IWritableGraph)), "graph must be of type IWritableGraph to use EditInteraction", graph);
		IWritableGraph writableGraph = graph as IWritableGraph;
		Point lastMousePosition = args.LastMousePosition;
		double x = lastMousePosition.X;
		Size plotAreaSize = args.PlotAreaSize;
		double num = x / plotAreaSize.Width;
		Point lastMousePosition2 = args.LastMousePosition;
		double y = lastMousePosition2.Y;
		Size plotAreaSize2 = args.PlotAreaSize;
		Point relativeValue = new Point(num, 1.0 - y / plotAreaSize2.Height);
		Plot selectedPlot = writableGraph.SelectedPlot;
		InputData inputData = null;
		PlotAreaMouseAction mouseAction = args.MouseAction;
		bool flag = true;
		if (selectedPlot == null)
		{
			inputData = CreateInputData();
			writableGraph.InputData.Add(inputData);
			writableGraph.SelectedPlot = writableGraph.GetInputPlot(writableGraph.InputData.IndexOf(inputData));
		}
		else
		{
			inputData = ((args.MouseAction == PlotAreaMouseAction.Click) ? writableGraph.GetInputDataAt(args.LastMousePosition) : null);
			if (inputData != null)
			{
				writableGraph.SelectedPlot = writableGraph.GetInputPlot(writableGraph.InputData.IndexOf(inputData));
			}
			else
			{
				int index = writableGraph.SelectedPlot.Index;
				if (index >= 0)
				{
					while (index >= writableGraph.InputData.Count)
					{
						writableGraph.InputData.Add(null);
						inputData = CreateInputData();
						writableGraph.InputData[writableGraph.InputData.Count - 1] = inputData;
					}
					inputData = writableGraph.InputData[index];
				}
				else
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			inputData.AddData(relativeValue, mouseAction);
		}
	}

	protected abstract InputData CreateInputData();
}
