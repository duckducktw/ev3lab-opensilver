using System;

namespace NationalInstruments.Controls.Data.Internal;

internal abstract class PipelinePort
{
	private readonly Type _dataType;

	private readonly PipelineStep _step;

	public Type DataType => _dataType;

	public PipelineStep Step => _step;

	public abstract bool IsConnected { get; }

	public bool IsValid
	{
		get
		{
			if (!Step.IsDisposed)
			{
				return Step.KnownPorts.Contains(this);
			}
			return false;
		}
	}

	protected PipelinePort(Type dataType, PipelineStep step)
	{
		_dataType = dataType;
		_step = step;
		Step.AddPorts(this);
	}

	public sealed override bool Equals(object other)
	{
		return object.ReferenceEquals(this, other);
	}

	public sealed override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
