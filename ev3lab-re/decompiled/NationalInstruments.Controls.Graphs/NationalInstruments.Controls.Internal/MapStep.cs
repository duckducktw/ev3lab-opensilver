using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal abstract class MapStep : PipelineStep
{
	private sealed class DefaultMapStep<TData> : MapStep
	{
		private IDataMapper<TData> TDataMapper => DataMapper.AssertType<IDataMapper<TData>>(new string[0]);

		public DefaultMapStep(IDataMapper<TData> dataMapper, int sourceDimension)
			: base(dataMapper, sourceDimension)
		{
		}

		protected override void ReceiveData(IBuffer rawData)
		{
			Buffer<TData> buffer = rawData.AssertType<Buffer<TData>>(new string[0]);
			if (_traits.Count > 0)
			{
				TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
				foreach (Trait trait in _traits)
				{
					traitQueryOptions.TraitType = trait.GetType();
					IEnumerable<Trait> traits = buffer.Traits.GetTraits(traitQueryOptions);
					Func<Trait, bool> predicate = (Trait t) => !trait.HasSameStructure(t, includeScope: false);
					if (traits.All(predicate))
					{
						buffer.Traits.Add(trait);
					}
				}
			}
			Buffer<double> buffer2 = TDataMapper.Map(buffer);
			IBuffer value = buffer2;
			PublishDataArgs publishArgs = new PublishDataArgs(Pair.CreateDictionary(SourcePort, value));
			PublishData(publishArgs);
		}
	}

	private static IGenericMaker<Func<IDataMapper, int, MapStep>> _defaultMapStepMaker;

	private readonly PipelineTargetPort _targetPort;

	private readonly PipelineSourcePort _sourcePort;

	private readonly IList<DataDimension> _dataDimensions = new List<DataDimension>();

	private readonly IList<Trait> _traits = new List<Trait>();

	private readonly IDataMapper _dataMapper;

	private readonly int _sourceDimension;

	public PipelineTargetPort TargetPort => _targetPort;

	public PipelineSourcePort SourcePort => _sourcePort;

	public IDataMapper DataMapper => _dataMapper;

	public int SourceDimension => _sourceDimension;

	public IList<DataDimension> DataDimensions => _dataDimensions;

	public IList<Trait> Traits => _traits;

	protected MapStep(IDataMapper dataMapper, int sourceDimension)
		: base(PipelineStepKind.Neutral)
	{
		_dataMapper = dataMapper;
		_sourceDimension = sourceDimension;
		_targetPort = new FixedTargetPort(dataMapper.DataType, this, 0);
		_sourcePort = new FixedSourcePort(typeof(double), this, 0, _targetPort);
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		yield return SourcePort;
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		yield return TargetPort;
	}

	public static MapStep CreateMapStep(IDataMapper dataMapper, int sourceDimension)
	{
		if (_defaultMapStepMaker == null)
		{
			_defaultMapStepMaker = GenericMemberUtility.CreateTypeMaker<IDataMapper, int, MapStep>(new Type[1] { typeof(DefaultMapStep<>) });
		}
		Func<IDataMapper, int, MapStep> func = _defaultMapStepMaker.Make(dataMapper.DataType);
		return func(dataMapper, sourceDimension);
	}

	internal sealed override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		IBuffer rawData = receiveArgs.Data[TargetPort];
		ReceiveData(rawData);
	}

	protected abstract void ReceiveData(IBuffer rawData);
}
