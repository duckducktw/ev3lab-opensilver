using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class DefaultPipeline : GraphPipelineBase
{
	private List<PipelineStep> _allSteps = new List<PipelineStep>();

	public BeginPipelineStep BeginPipeline { get; private set; }

	public DecomposeStep Decompose { get; private set; }

	public DefaultAdjusterStep Adjuster { get; private set; }

	public InputStep MapperInput { get; private set; }

	public MapStep[] Mappers { get; private set; }

	public HackedSynchronizerStep PostMapSynchronizer { get; private set; }

	public PublisherStep Publisher { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public DefaultPipeline(IEnumerable<PipelineStep> steps)
	{
		List<MapStep> list = new List<MapStep>();
		foreach (PipelineStep step in steps)
		{
			_allSteps.Add(step);
			if (step is BeginPipelineStep)
			{
				BeginPipeline = (BeginPipelineStep)step;
			}
			else if (step is DecomposeStep)
			{
				Decompose = (DecomposeStep)step;
			}
			else if (step is DefaultAdjusterStep)
			{
				Adjuster = (DefaultAdjusterStep)step;
			}
			else if (step is InputStep)
			{
				MapperInput = (InputStep)step;
			}
			else if (step is MapStep)
			{
				list.Add((MapStep)step);
			}
			else if (step is HackedSynchronizerStep)
			{
				PostMapSynchronizer = (HackedSynchronizerStep)step;
			}
			else if (step is PublisherStep)
			{
				Publisher = (PublisherStep)step;
			}
		}
		Mappers = list.ToArray();
		BeginPipeline.GuardParam("steps").Satisfies(BeginPipeline != null, "There must be a BeginPipeline step present", new object[0]);
		Decompose.GuardParam("steps").Satisfies(Decompose != null, "A DecomposeStep must be provided.", new object[0]);
		Adjuster.GuardParam("steps").Satisfies(Adjuster != null, "A Cartesian adjuster step must be provided.", new object[0]);
		MapperInput.GuardParam("steps").Satisfies(MapperInput != null, "A second array publisher step for re-pushing must be provided.", new object[0]);
		Mappers.GuardParam("steps").Satisfies(Mappers.Length != 0, "One or more map steps must be provided.", new object[0]);
		Publisher.GuardParam("steps").Satisfies(Publisher != null, "A publisher step must be provided.", new object[0]);
	}

	public override void ReceiveRawData(object data)
	{
		data.GuardParam("data").NotNull();
		BeginPipeline.ReceiveValue(data);
	}

	public override void ReceiveCachedData(IList<IBuffer> data)
	{
		data.GuardParam("data").NotNull();
		MapperInput.ReceiveData(data);
	}

	protected override void DisposeCore()
	{
		_allSteps.ForEach((PipelineStep step) =>
		{
			step.Dispose();
		});
		_allSteps.Clear();
		base.DisposeCore();
	}
}
