using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MethodCallSignature : Content
{
	private QualifiedName _methodName;

	private QualifiedName _iconName;

	private QualifiedName _geometryName;

	public QualifiedName IconName
	{
		get
		{
			return _iconName;
		}
		set
		{
			_iconName = value;
		}
	}

	public QualifiedName GeometryName
	{
		get
		{
			return _geometryName;
		}
		set
		{
			_geometryName = value;
		}
	}

	public QualifiedName MethodName
	{
		get
		{
			return _methodName;
		}
		set
		{
			if (_methodName != value)
			{
				_methodName = value;
			}
		}
	}

	public MethodCallSignature()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	public MethodCallSignature(string name, QualifiedName iconName, QualifiedName geometryName)
	{
		IconName = iconName;
		GeometryName = geometryName;
	}
}
