using System;
using System.Linq.Expressions;
using System.Windows;

namespace NationalInstruments.X3.Plugins;

public abstract class ViewModelBase : NotifyingChangesBase, IDisposable
{
	public abstract Type ViewType { get; }

	public CommandMap Commands { get; private set; }

	protected virtual PropertyGetOptions DefaultGetOptions => PropertyGetOptions.None;

	protected virtual PropertySetOptions DefaultSetOptions => PropertySetOptions.None;

	protected ViewModelBase()
	{
		Commands = new CommandMap(this);
	}

	public override void Set<T>(Expression<Func<object, T>> propertyExpression, T value, PropertySetOptions? options = null)
	{
		PropertySetOptions propertySetOptions = options ?? DefaultSetOptions;
		base.Set(propertyExpression, value, options);
		if (propertySetOptions.HasFlag(PropertySetOptions.UpdatesCanExecute))
		{
			Commands.UpdateCanExecute();
		}
	}

	public virtual void OnShown(params object[] args)
	{
	}

	public virtual void Dispose()
	{
	}
}
public class ViewModelBase<TView> : ViewModelBase where TView : FrameworkElement
{
	public override Type ViewType => typeof(TView);

	protected ViewModelBase()
	{
	}
}
