using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Input;

namespace NationalInstruments.X3.Plugins;

public sealed class CommandMap : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private class MethodInfoCommand : ICommand
	{
		private readonly MethodInfo executedMember;

		private readonly MethodInfo canExecuteMember;

		private readonly object target;

		private readonly bool executedTakesParam;

		private readonly bool canExecuteTakesParam;

		public event EventHandler CanExecuteChanged;

		public MethodInfoCommand(MethodInfo executedMember, MethodInfo canExecuteMember, object target)
		{
			this.executedMember = executedMember;
			this.canExecuteMember = canExecuteMember;
			this.target = target;
			executedTakesParam = executedMember.GetParameters().Length > 0;
			canExecuteTakesParam = (object)canExecuteMember != null && canExecuteMember.GetParameters().Length > 0;
		}

		public void Execute(object param)
		{
			executedMember.Invoke(target, executedTakesParam ? new object[1] { param } : null);
		}

		public bool CanExecute(object param)
		{
			if ((object)canExecuteMember != null)
			{
				return (bool)canExecuteMember.Invoke(target, canExecuteTakesParam ? new object[1] { param } : null);
			}
			return true;
		}

		public void OnCanExecuteChanged()
		{
			if (CanExecuteChanged != null)
			{
				CanExecuteChanged(this, EventArgs.Empty);
			}
		}
	}

	private readonly object commandTarget;

	private readonly Dictionary<string, object> state;

	public ICollection<string> Keys => state.Keys;

	public ICollection<object> Values => state.Values;

	public object this[string key]
	{
		get
		{
			if (!TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException();
			}
			return value;
		}
		set
		{
			state[key] = value;
		}
	}

	public int Count => state.Count;

	public bool IsReadOnly => false;

	public CommandMap(object commandTarget)
	{
		this.commandTarget = commandTarget;
		state = new Dictionary<string, object>();
	}

	public void Add(string key, object value)
	{
		state.Add(key, value);
	}

	public bool Remove(string key)
	{
		return state.Remove(key);
	}

	public bool ContainsKey(string key)
	{
		return true;
	}

	public bool TryGetValue(string key, out object value)
	{
		if (state.TryGetValue(key, out value))
		{
			return true;
		}
		string executedMemberName = $"On{key}";
		string canExecuteMemberName = $"Can{key}";
		IEnumerable<MethodInfo> declaredMethods = GetDeclaredMethods(commandTarget);
		MethodInfo executedMember = declaredMethods.Single((MethodInfo method) => method.Name == executedMemberName);
		MethodInfo canExecuteMember = declaredMethods.SingleOrDefault((MethodInfo method) => method.Name == canExecuteMemberName);
		value = new MethodInfoCommand(executedMember, canExecuteMember, commandTarget);
		state.Add(key, value);
		return true;
	}

	private IEnumerable<MethodInfo> GetDeclaredMethods(object obj)
	{
		return GetDeclaredMethods(obj.GetType());
	}

	private IEnumerable<MethodInfo> GetDeclaredMethods(Type typeInfo)
	{
		try
		{
			MethodInfo[] methods = typeInfo.GetMethods();
			for (int i = 0; i < methods.Length; i++)
			{
				yield return methods[i];
			}
		}
		finally
		{
		}
		if ((object)typeInfo.BaseType == null)
		{
			yield break;
		}
		foreach (MethodInfo declaredMethod in GetDeclaredMethods(typeInfo.BaseType))
		{
			yield return declaredMethod;
		}
	}

	public void UpdateCanExecute()
	{
		foreach (MethodInfoCommand value in state.Values)
		{
			value.OnCanExecuteChanged();
		}
	}

	public void Add(KeyValuePair<string, object> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		state.Clear();
	}

	public bool Contains(KeyValuePair<string, object> item)
	{
		return ((ICollection<KeyValuePair<string, object>>)state).Contains(item);
	}

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<string, object>>)state).CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<string, object> item)
	{
		return ((ICollection<KeyValuePair<string, object>>)state).Remove(item);
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return state.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
