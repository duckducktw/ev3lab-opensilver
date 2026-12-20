using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal abstract class PipelineStep : IIndicateDisposed, IDisposable
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly char[] _addressSeparators = new char[2]
	{
		Path.DirectorySeparatorChar,
		Path.AltDirectorySeparatorChar
	};

	private readonly List<PipelinePort> _knownPorts = new List<PipelinePort>();

	private readonly PipelineStepKind _kind;

	private BufferPool _bufferManager;

	public PipelineStepKind Kind
	{
		[AccessibleAfterDispose]
		get
		{
			return _kind;
		}
	}

	public BufferPool BufferManager
	{
		get
		{
			GuardNotDisposed();
			return _bufferManager ?? (_bufferManager = BufferPool.Default);
		}
		set
		{
			GuardNotDisposed();
			_bufferManager = value;
		}
	}

	public bool IsActingAsTarget
	{
		get
		{
			GuardNotDisposed();
			IEnumerable<PipelineTargetPort> source = from targetPort in KnownPorts.OfType<PipelineTargetPort>()
				where targetPort.IsConnected
				select targetPort;
			if (Kind.HasFlag(PipelineStepKind.Target))
			{
				return Kind.HasFlag(PipelineStepKind.Source).Implies(source.Any());
			}
			return false;
		}
	}

	public bool IsActingAsSource
	{
		get
		{
			GuardNotDisposed();
			if (Kind.HasFlag(PipelineStepKind.Source))
			{
				return Kind.HasFlag(PipelineStepKind.Target).Implies(!IsActingAsTarget);
			}
			return false;
		}
	}

	internal IList<PipelinePort> KnownPorts => _knownPorts;

	public bool IsDisposed { get; private set; }

	protected PipelineStep(PipelineStepKind kind)
	{
		_kind = kind;
	}

	public abstract IEnumerable<PipelineTargetPort> GetTargetPorts();

	public abstract IEnumerable<PipelineSourcePort> GetSourcePorts();

	internal void PublishData(PublishDataArgs publishArgs)
	{
		List<Action> list = (from port in publishArgs.Data.Keys
			let guard = port.GuardValue("port").NotNull().Satisfies(port.Step == this, "Step {0} cannot impersonate data published by other step {1} on port {2}.", this, port.Step, port)
			from connection in port.Connections
			group connection by connection.Step into connectionGroup
			let step = connectionGroup.Key
			let receiveArgs = CreateReceiveDataArgs(connectionGroup, publishArgs)
			select (Action)(() =>
			{
				step.ReceiveData(receiveArgs);
			})).ToList();
		publishArgs.Data.Values.ForEach((IBuffer buffer) =>
		{
			buffer.Dispose();
		});
		list.ForEach((Action sender) =>
		{
			sender();
		});
	}

	private static ReceiveDataArgs CreateReceiveDataArgs(IEnumerable<PipelineTargetPort> connections, PublishDataArgs publishArgs)
	{
		IEnumerable<KeyValuePair<PipelineTargetPort, IBuffer>> data = from connection in connections
			from sourcePort in connection.Sources
			where publishArgs.Data.ContainsKey(sourcePort)
			select Pair.CreateDictionary(connection, publishArgs.Data[sourcePort].GetReadable());
		return new ReceiveDataArgs(data);
	}

	internal abstract void ReceiveData(ReceiveDataArgs receiveArgs);

	protected internal virtual void Validate()
	{
	}

	public void Dispose()
	{
		DisposeManagedResources();
		DisposeUnmanagedResources();
		IsDisposed = true;
		GC.SuppressFinalize(this);
	}

	~PipelineStep()
	{
		DisposeUnmanagedResources();
		IsDisposed = true;
	}

	protected virtual void DisposeManagedResources()
	{
		KnownPorts.OfType<PipelineTargetPort>().Union(from sourcePort in KnownPorts.OfType<PipelineSourcePort>()
			from targetPort in sourcePort.Connections
			select targetPort).ToArray()
			.ForEach((PipelineTargetPort port) =>
			{
				if (port.IsConnected)
				{
					port.Disconnect();
				}
			});
	}

	protected virtual void DisposeUnmanagedResources()
	{
	}

	[DebuggerHidden]
	protected void GuardNotDisposed()
	{
		if (IsDisposed)
		{
			throw new ObjectDisposedException(ToString());
		}
	}

	internal void AddPorts(PipelinePort port)
	{
		if (!_knownPorts.Contains(port))
		{
			_knownPorts.Add(port);
		}
	}
}
