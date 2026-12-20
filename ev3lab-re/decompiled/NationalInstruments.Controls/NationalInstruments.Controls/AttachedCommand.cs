using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.Controls;

public abstract class AttachedCommand<T> : DependencyObject, ICommand where T : class
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "this is to ensure that we can create commands for particular types")]
	public static readonly DependencyProperty AttachedObjectProperty = DependencyProperty.Register("AttachedObject", typeof(T), typeof(AttachedCommand<T>), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is AttachedCommand<T> attachedCommand)
		{
			attachedCommand.OnAttachedObjectChanged(e.OldValue as T, e.NewValue as T);
		}
	})));

	public T AttachedObject
	{
		get
		{
			return (T)((DependencyObject)this).GetValue(AttachedObjectProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AttachedObjectProperty, (object)value);
		}
	}

	public event EventHandler CanExecuteChanged;

	protected virtual void OnAttachedObjectChanged(T oldObject, T newObject)
	{
		OnCanExecuteChanged();
	}

	public virtual bool CanExecute(object parameter)
	{
		return AttachedObject != null;
	}

	protected virtual void OnCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	public abstract void Execute(object parameter);

	static AttachedCommand()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
