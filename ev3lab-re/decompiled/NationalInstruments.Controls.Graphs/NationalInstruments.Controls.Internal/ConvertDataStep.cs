using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class ConvertDataStep : PipelineStep
{
	private sealed class DefaultConverterStep<TData, TResult> : ConvertDataStep
	{
		private readonly IOpConversion<TData, TResult> _converter;

		public DefaultConverterStep()
			: base(typeof(TData), typeof(TResult))
		{
			_converter = DataTypeDescriptors.GetConverter<TData, TResult>();
			this.GuardValue("this").Satisfies(_converter != null, "Could not find conversion from type {0} to type {1}.", typeof(TData).GetDisplayName(), typeof(TResult).GetDisplayName());
		}

		protected override IBuffer ConvertData(IBuffer buffer)
		{
			Buffer<TData> buffer2 = buffer.AssertType<Buffer<TData>>(new string[0]);
			return buffer2.Transform<TResult>(TryTransform, default, buffer2.Unit, buffer2.Traits.GetTraits<Trait>());
		}

		private bool TryTransform(TData value, out TResult result)
		{
			ConversionResult conversionResult = _converter.TryConvert(value, out result);
			return conversionResult != ConversionResult.LossOfIdentity;
		}
	}

	private readonly PipelineSourcePort _sourcePort;

	private readonly PipelineTargetPort _targetPort;

	private static readonly IGenericMaker<Func<ConvertDataStep>> _convertDataStepMaker = GenericMemberUtility.CreateTypeMaker<ConvertDataStep>(new Type[1] { typeof(DefaultConverterStep<, >) });

	public PipelineTargetPort TargetPort => _targetPort;

	public PipelineSourcePort SourcePort => _sourcePort;

	protected ConvertDataStep(Type dataType, Type resultType)
		: base(PipelineStepKind.Neutral)
	{
		_targetPort = new FixedTargetPort(dataType, this, 0);
		_sourcePort = new FixedSourcePort(resultType, this, 0, _targetPort);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		yield return _targetPort;
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		yield return _sourcePort;
	}

	public static ConvertDataStep CreateConverterStep(Type dataType, Type resultType)
	{
		Func<ConvertDataStep> func = _convertDataStepMaker.Make(dataType, resultType);
		return func();
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		IBuffer buffer = receiveArgs.Data.Values.Single();
		IBuffer value = ConvertData(buffer);
		PublishDataArgs publishArgs = new PublishDataArgs(Pair.CreateDictionary(_sourcePort, value));
		PublishData(publishArgs);
	}

	protected abstract IBuffer ConvertData(IBuffer buffer);
}
