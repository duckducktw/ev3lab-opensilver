using System;
using System.Collections.Generic;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class DataItem
{
	public bool AdaptToDiagramType { get; private set; }

	public IList<DataItemBindingInfo> BindingInfo { get; private set; }

	public int BufferSize { get; private set; }

	public bool IsLatched { get; private set; }

	public string CompiledName { get; set; }

	public DataItemConnectorPaneConfiguration ConnectorPaneConfiguration { get; private set; }

	public int ConnectorPaneIndex { get; private set; }

	public IDataType DataType { get; set; }

	public object DefaultValue { get; set; }

	public string Name { get; private set; }

	public VirtualInstrument ParentVI { get; private set; }

	public int UniqueId { get; private set; }

	internal DataItem(VirtualInstrument parentVI, string name, IDataType dataType, object defaultValue, bool adaptToType, int bufferSize, bool isLatched, IList<DataItemBindingInfo> bindingInfo, DataItemConnectorPaneConfiguration connectorPaneConfiguration, int connectorPaneIndex)
	{
		parentVI.VerifyArgumentIsNotNull("parentVI");
		name.VerifyArgumentIsNotNull("name");
		if (connectorPaneConfiguration != DataItemConnectorPaneConfiguration.None && connectorPaneIndex < 0)
		{
			throw new ArgumentException("DataItem cannot be configured to be on the connector pane with an invalid connector pane index.", "connectorPaneIndex");
		}
		if (connectorPaneConfiguration == DataItemConnectorPaneConfiguration.None && connectorPaneIndex >= 0)
		{
			throw new ArgumentException("DataItem cannot have a connector pane index without having a connector pane direction.");
		}
		if (defaultValue != null)
		{
			IDataType dataType2 = defaultValue.GetDataType();
			if (bufferSize > 1)
			{
				if (!dataType2.IsGenericType || !dataType.IsAssignableFrom(dataType2.GetGenericArguments()[0]))
				{
					throw new ArgumentException("DataItem's type does not match the type of its default value");
				}
			}
			else if (!dataType.IsAssignableFrom(dataType2))
			{
				throw new ArgumentException("DataItem's type does not match the type of its default value");
			}
		}
		ParentVI = parentVI;
		Name = name;
		CompiledName = name;
		DataType = dataType;
		DefaultValue = defaultValue;
		AdaptToDiagramType = adaptToType;
		BufferSize = bufferSize;
		IsLatched = isLatched;
		BindingInfo = bindingInfo;
		ConnectorPaneConfiguration = connectorPaneConfiguration;
		ConnectorPaneIndex = connectorPaneIndex;
		UniqueId = parentVI.GetNextDataItemUniqueId();
		ParentVI.AssociateDataItem(this);
	}

	public T GetAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return ParentVI.GetAttribute(token, this);
	}

	public T GetAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return ParentVI.GetAttribute(token, this);
	}

	public bool HasAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return ParentVI.HasAttribute(token, this);
	}

	public bool HasAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return ParentVI.HasAttribute(token, this);
	}

	public void SetAttribute<T>(AttributeToken<T> token, T value) where T : new()
	{
		ParentVI.SetAttribute(token, this, value);
	}

	public void SetAttribute<T>(SparseAttributeToken<T> token, T value) where T : new()
	{
		ParentVI.SetAttribute(token, this, value);
	}
}
