using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class PropertyEditorTransaction : IDisposable
{
	private IPropertyEditContext _openContext;

	private readonly Stack<IPropertyEditContext> _committedContexts;

	private bool _closed;

	public PropertyEditorTransaction()
	{
		_committedContexts = new Stack<IPropertyEditContext>();
	}

	public void Dispose()
	{
		if (!_closed)
		{
			Fail();
		}
		GC.SuppressFinalize(this);
	}

	public void Fail()
	{
		if (!_closed)
		{
			if (_openContext != null)
			{
				_openContext.Cancel();
				_openContext = null;
			}
			while (_committedContexts.Count != 0)
			{
				IPropertyEditContext propertyEditContext = _committedContexts.Pop();
				propertyEditContext.Rollback();
			}
			_closed = true;
		}
	}

	public void Commit()
	{
		if (!_closed)
		{
			if (_openContext != null)
			{
				_openContext.Commit();
				_openContext = null;
			}
			_committedContexts.Clear();
			_closed = true;
		}
	}

	public void BeginCurrent(IPropertyEditContext context)
	{
		Verifier.Verify(!_closed, () =>
		{
			throw new InvalidOperationException("cannot add to a closed property edit");
		});
		context.VerifyValueIsNotNull("context");
		Verifier.Verify(_openContext == null, () =>
		{
			throw new InvalidOperationException("cannot add to a property edit with a pending batch");
		});
		_openContext = context;
		_openContext.BeginEdit();
	}

	public void CommitCurrent()
	{
		if (_openContext != null)
		{
			_openContext.Commit();
			_committedContexts.Push(_openContext);
			_openContext = null;
		}
	}

	public void CancelCurrent()
	{
		if (_openContext != null)
		{
			_openContext.Cancel();
			_openContext = null;
		}
	}
}
