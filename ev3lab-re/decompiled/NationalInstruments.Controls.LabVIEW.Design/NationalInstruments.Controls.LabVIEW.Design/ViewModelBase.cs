using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace NationalInstruments.Controls.LabVIEW.Design;

public abstract class ViewModelBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged<T>(Expression<Func<T>> propertyExpression)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(GetPropertyName(propertyExpression)));
	}

	protected internal string GetPropertyName<T>(Expression<Func<T>> expression)
	{
		expression.VerifyArgumentIsNotNull("expression");
		MemberExpression memberExpression = expression.Body as MemberExpression;
		memberExpression.VerifyValueIsNotNull("memberExpression");
		return memberExpression.Member.Name;
	}
}
