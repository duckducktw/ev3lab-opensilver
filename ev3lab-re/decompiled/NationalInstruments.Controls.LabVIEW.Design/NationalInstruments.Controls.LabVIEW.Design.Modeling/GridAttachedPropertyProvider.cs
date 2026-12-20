using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[Export(typeof(IAttachedPropertyProvider))]
public class GridAttachedPropertyProvider : IAttachedPropertyProvider
{
	private static readonly Lazy<FieldInfo> _row = new Lazy<FieldInfo>(() => typeof(Grid).GetField("RowProperty"));

	private static readonly Lazy<FieldInfo> _column = new Lazy<FieldInfo>(() => typeof(Grid).GetField("ColumnProperty"));

	private static readonly Lazy<FieldInfo> _rowSpan = new Lazy<FieldInfo>(() => typeof(Grid).GetField("RowSpanProperty"));

	private static readonly Lazy<FieldInfo> _columnSpan = new Lazy<FieldInfo>(() => typeof(Grid).GetField("ColumnSpanProperty"));

	public IEnumerable<FieldInfo> GetAttachedProperties(XamlElement element)
	{
		if (element.Parent is GridModelElement)
		{
			yield return _row.Value;
			yield return _column.Value;
			yield return _rowSpan.Value;
			yield return _columnSpan.Value;
		}
	}
}
