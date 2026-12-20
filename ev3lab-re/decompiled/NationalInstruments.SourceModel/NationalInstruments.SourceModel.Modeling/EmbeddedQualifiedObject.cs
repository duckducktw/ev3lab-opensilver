using System;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class EmbeddedQualifiedObject : IQualifiedObject
{
	private Element _outerElement;

	private QualifiedName _name;

	public QualifiedName Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "Cannot be null, use QualifiedName.Empty");
			}
			if (!_name.Equals(value))
			{
				QualifiedName name = _name;
				SetNameField(value);
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Name", name, _name, (QualifiedName n, TransactionItemCallbackReason _) =>
				{
					SetNameField(n);
				}, TransactionHints.None);
			}
		}
	}

	public IQualifiedScope ParentScope => _outerElement.GetParentScope();

	public EmbeddedQualifiedObject(Element outerElement)
	{
		_outerElement = outerElement;
		_name = QualifiedName.Empty;
	}

	private void SetNameField(QualifiedName newName)
	{
		QualifiedName name = _name;
		_name = newName;
		if (_outerElement.GetParentScope() is IElementQualifiedScope elementQualifiedScope)
		{
			elementQualifiedScope.UpdateQualifiedObjectName((IQualifiedObject)_outerElement, name);
		}
	}
}
