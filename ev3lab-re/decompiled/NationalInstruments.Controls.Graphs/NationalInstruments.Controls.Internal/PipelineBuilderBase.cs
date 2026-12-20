using System;
using System.Collections.Generic;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal abstract class PipelineBuilderBase<TPipeline, TDescription> where TPipeline : GraphPipelineBase where TDescription : DataItemDescription<TPipeline>
{
	public Action<int, RelativeDataCollection> PublishTarget { get; private set; }

	public Trait DecomposeOption { get; private set; }

	protected PipelineBuilderBase(Action<int, RelativeDataCollection> publishTarget, Trait decomposeOption)
	{
		PublishTarget = publishTarget;
		DecomposeOption = decomposeOption;
	}

	public bool ArePipelinesCompatible(IList<TDescription> descriptions)
	{
		return ArePipelinesCompatibleCore(descriptions);
	}

	public void BuildPipelines(IEnumerable<TDescription> descriptions)
	{
		IDictionary<int, TPipeline> dictionary = CreatePipelines(descriptions);
		foreach (TDescription description in descriptions)
		{
			TDescription current = description;
			TPipeline pipeline = dictionary[current.DataIndex];
			current.ReplacePipeline(pipeline);
		}
	}

	protected abstract bool ArePipelinesCompatibleCore(IList<TDescription> descriptions);

	protected abstract IDictionary<int, TPipeline> CreatePipelines(IEnumerable<TDescription> descriptions);
}
