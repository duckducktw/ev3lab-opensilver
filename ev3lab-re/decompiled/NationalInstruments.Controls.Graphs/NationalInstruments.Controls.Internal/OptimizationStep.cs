using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class OptimizationStep : PipelineStep
{
	private readonly DataCulling _culling;

	private readonly DataDecimation _decimation;

	private readonly Func<Size> _getRenderAreaSize;

	private readonly int[] _horizontalIndices;

	private readonly int[] _verticalIndices;

	public ExpandablePortCollection Ports { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "culling", Justification = "Placeholder parameter")]
	public OptimizationStep(DataCulling culling, DataDecimation decimation, Func<Size> getRenderAreaSize, IList<int> horizontalIndices, IList<int> verticalIndices)
		: base(PipelineStepKind.Neutral)
	{
		_culling = DataCulling.None;
		_decimation = decimation;
		_getRenderAreaSize = getRenderAreaSize;
		_horizontalIndices = horizontalIndices.ToArray();
		_verticalIndices = verticalIndices.ToArray();
		Ports = new ExpandablePortCollection(CreatePorts);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		return Ports.GetTargetPorts();
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return Ports.GetSourcePorts();
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Buffer<double>> data = from kvp in receiveArgs.Data
			orderby kvp.Key.AssertType<FixedTargetPort>(new string[0]).Index
			select kvp.Value.AssertType<Buffer<double>>(new string[0]);
		RelativeDataCollection relativeDataCollection = new RelativeDataCollection(data);
		RelativeDataCollection relativeDataCollection2 = _culling.Cull(relativeDataCollection, _horizontalIndices, _verticalIndices);
		Size screenSize = _getRenderAreaSize();
		RelativeDataCollection relativeDataCollection3 = ((screenSize.Width >= 1.0 && screenSize.Height >= 1.0) ? _decimation.Decimate(relativeDataCollection2, _horizontalIndices, _verticalIndices, screenSize) : relativeDataCollection2);
		Dictionary<PipelineSourcePort, IBuffer> dictionary = new Dictionary<PipelineSourcePort, IBuffer>(relativeDataCollection3.Count);
		for (int num = 0; num < relativeDataCollection3.Count; num++)
		{
			Buffer<double> buffer = relativeDataCollection3[num];
			dictionary.Add(Ports[num].Item2, buffer.GetReadable());
		}
		relativeDataCollection.DisposeAll();
		relativeDataCollection2.DisposeAll();
		relativeDataCollection3.DisposeAll();
		PublishDataArgs publishArgs = new PublishDataArgs(dictionary);
		PublishData(publishArgs);
	}

	private Pair<PipelineTargetPort, PipelineSourcePort> CreatePorts(int index)
	{
		PipelineTargetPort pipelineTargetPort = new FixedTargetPort(typeof(object), this, index);
		PipelineSourcePort item = new FixedSourcePort(typeof(object), this, index, pipelineTargetPort);
		return Pair.Create(pipelineTargetPort, item);
	}
}
