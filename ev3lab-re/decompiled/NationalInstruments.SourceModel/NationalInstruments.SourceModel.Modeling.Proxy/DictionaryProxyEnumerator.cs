using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT014:TypesDoNotHavePublicEnumerators", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT014:TypesDoNotHavePublicEnumerators", Justification = "TODO")]
public sealed class DictionaryProxyEnumerator : IEnumerator<KeyValuePair<object, XamlElement>>, IDisposable, IEnumerator
{
	private DictionaryModelElement _proxy;

	private IEnumerator _keyEnumerator;

	public KeyValuePair<object, XamlElement> Current => new KeyValuePair<object, XamlElement>(_keyEnumerator.Current, _proxy[_keyEnumerator.Current]);

	object IEnumerator.Current => Current;

	internal DictionaryProxyEnumerator(DictionaryModelElement xamlElement)
	{
		_proxy = xamlElement;
		_keyEnumerator = xamlElement.Keys.GetEnumerator();
	}

	public bool MoveNext()
	{
		return _keyEnumerator.MoveNext();
	}

	public void Reset()
	{
		_keyEnumerator.Reset();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "disposeUnmanaged", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void Dispose(bool disposeUnmanaged)
	{
	}

	public void Dispose()
	{
		Dispose(disposeUnmanaged: false);
		GC.SuppressFinalize(this);
	}
}
