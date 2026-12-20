using System.Collections;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class MultiEnumerator : IEnumerator
{
	private readonly IEnumerator[] _enumerators;

	private int _currentEnumerator;

	public object Current => _enumerators[_currentEnumerator].Current;

	public MultiEnumerator(params IEnumerator[] enumerators)
	{
		_enumerators = enumerators;
		_currentEnumerator = 0;
	}

	public bool MoveNext()
	{
		bool flag = false;
		while (!flag && _currentEnumerator < _enumerators.Length)
		{
			flag = _enumerators[_currentEnumerator].GetValueOrDefault((IEnumerator e) => e.MoveNext());
			if (!flag)
			{
				_currentEnumerator++;
			}
		}
		return flag;
	}

	void IEnumerator.Reset()
	{
		throw ExceptionBuilderBase.NotSupported();
	}
}
