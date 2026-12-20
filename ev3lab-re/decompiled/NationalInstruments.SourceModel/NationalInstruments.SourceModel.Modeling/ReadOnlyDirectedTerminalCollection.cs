using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ReadOnlyDirectedTerminalCollection : IList<Terminal>, ICollection<Terminal>, IEnumerable<Terminal>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged
{
	private readonly Direction _direction;

	private readonly IList<Terminal> _terminals;

	public Terminal this[int index]
	{
		get
		{
			int num = 0;
			for (int i = 0; i < _terminals.Count; i++)
			{
				if (_terminals[i].Direction == _direction)
				{
					if (num == index)
					{
						return _terminals[i];
					}
					num++;
				}
			}
			return null;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public int Count => _terminals.Where((Terminal t) => t.Direction == _direction).Count();

	public bool IsReadOnly => true;

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	public ReadOnlyDirectedTerminalCollection(IParentChildCollection<Terminal> terminals, Direction direction)
	{
		_terminals = terminals;
		terminals.CollectionChanged += TerminalsCollectionChanged;
		_direction = direction;
	}

	public int IndexOf(Terminal item)
	{
		int num = 0;
		for (int i = 0; i < _terminals.Count; i++)
		{
			if (_terminals[i].Direction == _direction)
			{
				if (_terminals[i] == item)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public void Insert(int index, Terminal item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void Add(Terminal item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(Terminal item)
	{
		int num = IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		return true;
	}

	public void CopyTo(Terminal[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(Terminal item)
	{
		throw new NotImplementedException();
	}

	public IEnumerator<Terminal> GetEnumerator()
	{
		foreach (Terminal terminal in _terminals)
		{
			if (terminal.Direction == _direction)
			{
				yield return terminal;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void TerminalsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (CollectionChanged == null)
		{
			return;
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if ((e.NewItems[0] as Terminal).Direction == _direction)
			{
				CollectionChanged(this, new NotifyCollectionChangedEventArgs(e.Action, e.NewItems[0], e.NewStartingIndex));
				NotifyCountChanged();
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			if ((e.OldItems[0] as Terminal).Direction == _direction)
			{
				CollectionChanged(this, new NotifyCollectionChangedEventArgs(e.Action, e.OldItems[0], e.OldStartingIndex));
				NotifyCountChanged();
			}
			break;
		case NotifyCollectionChangedAction.Replace:
			if ((e.NewItems[0] as Terminal).Direction == _direction)
			{
				CollectionChanged(this, new NotifyCollectionChangedEventArgs(e.Action, e.NewItems[0], e.OldItems[0], e.NewStartingIndex));
				NotifyCountChanged();
			}
			break;
		case NotifyCollectionChangedAction.Reset:
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(e.Action));
			NotifyCountChanged();
			break;
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private void NotifyCountChanged()
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs("Count"));
		}
	}
}
