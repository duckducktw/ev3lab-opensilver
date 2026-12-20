using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DataAccessor : Node, IMergeSource
{
	private NodeTerminal _terminal;

	private DataItem _dataItem;

	private string _dataItemName = string.Empty;

	public string DataItemName
	{
		get
		{
			if (DataItem != null)
			{
				return QualifiedName.ToStringOrDefault(DataItem.Name);
			}
			return CachedDataItemName;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (DataItem != null)
				{
					DataItem.Name = new QualifiedName(value);
				}
				else
				{
					CachedDataItemName = value;
				}
			}
		}
	}

	private string CachedDataItemName
	{
		get
		{
			return _dataItemName;
		}
		set
		{
			if (_dataItemName != value)
			{
				string dataItemName = _dataItemName;
				_dataItemName = value;
				TransactionRecruiter.EnlistPropertyItem(this, "DataItemName", dataItemName, _dataItemName, (string d, TransactionItemCallbackReason _) =>
				{
					_dataItemName = value;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DataItem DataItem
	{
		get
		{
			return _dataItem;
		}
		set
		{
			if (value == _dataItem)
			{
				return;
			}
			DataItem dataItem = _dataItem;
			_dataItem = value;
			TransactionRecruiter.EnlistPropertyItem(this, "DataItem", dataItem, _dataItem, (DataItem d, TransactionItemCallbackReason _) =>
			{
				_dataItem = d;
			}, TransactionHints.Semantic);
			if (State == ContentState.Attached)
			{
				dataItem?.RemoveLinkedDataAccessor(this);
				if (_dataItem != null)
				{
					_dataItem.AddLinkedDataAccessor(this);
				}
			}
			UpdateFromDataItem();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Makes sense to me")]
	public NodeTerminal Terminal => _terminal;

	public Direction Direction
	{
		get
		{
			return _terminal.Direction;
		}
		set
		{
			_terminal.Direction = value;
			UpdateTerminalGeometry();
		}
	}

	public IEnumerable<Element> ItemsToAddToSelection => Enumerable.Empty<Element>();

	public IEnumerable<Element> ItemsToAddToBuilder
	{
		get
		{
			List<Element> list = new List<Element>();
			list.Add(DataItem);
			return list;
		}
	}

	public DataAccessor()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Width = 100.0;
		Height = 14.0;
		_terminal = new NodeTerminal(Direction.Input, BuiltinDataType.Double, "Value", string.Empty, new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
		Terminals.Add(_terminal);
		_terminal.PropertyChanged += TerminalPropertyChanged;
		RequiresAncestorDeleting = true;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitDataAccessor(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public static DataAccessor CreateFromTerminal(WireableTerminal sourceTerminal, bool createReadDataAccessor)
	{
		return CreateFromTerminalOverrideParts(sourceTerminal, createReadDataAccessor, sourceTerminal.Name, sourceTerminal.DataType);
	}

	public static DataAccessor CreateFromTerminalOverrideParts(WireableTerminal sourceTerminal, bool createReadDataAccessor, string name, IDataType overrideType)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(sourceTerminal);
		if (virtualInstrument == null)
		{
			throw new InvalidOperationException("Cannot create data accessor from terminal not in a vi.");
		}
		if (string.IsNullOrEmpty(name) && sourceTerminal.Parent is DataAccessor)
		{
			DataAccessor dataAccessor = (DataAccessor)sourceTerminal.Parent;
			name = dataAccessor.DataItemName;
		}
		return Create(virtualInstrument, sourceTerminal.Diagram, name, overrideType, createReadDataAccessor, sourceTerminal.DefaultValue, sourceTerminal.CurrentValue);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "It's fine.")]
	public static DataAccessor Create(VirtualInstrument vi, Diagram diagram, string name, IDataType dataType, bool isInput, object defaultValue, object currentValue)
	{
		DataItem dataItem = DataItem.Create(vi, name, dataType, isInput, defaultValue, currentValue);
		DataAccessor dataAccessor = new DataAccessor();
		dataAccessor.Direction = ((!isInput) ? Direction.Input : Direction.Output);
		dataAccessor.DataItem = dataItem;
		diagram.Children.Add(dataAccessor);
		return dataAccessor;
	}

	public DataAccessor DuplicateDataAccessor()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		DataAccessor dataAccessor = new DataAccessor();
		dataAccessor.Direction = Direction;
		dataAccessor.DataItem = DataItem;
		dataAccessor.Left = Left;
		dataAccessor.Top = Top;
		Parent.Children.Add(dataAccessor);
		RelativeLocation relativeLocation = RelativeLocation.Above | RelativeLocation.Below;
		Point val = IViewDiagramHelpers.FindOpenSpace(toLook: (dataAccessor.Terminals.First().Direction != Direction.Output) ? (relativeLocation | RelativeLocation.Right) : (relativeLocation | RelativeLocation.Left), diagram: dataAccessor.Diagram, element: dataAccessor);
		dataAccessor.Left = val.X;
		dataAccessor.Top = val.Y;
		return dataAccessor;
	}

	internal void UpdateFromDataItem()
	{
		if (DataItem != null)
		{
			CachedDataItemName = QualifiedName.ToStringOrDefault(DataItem.Name);
			_terminal.DataType = DataItem.DataType;
		}
	}

	public void UpdateTerminalGeometry()
	{
		Terminal.RelativeHotspotX = ((Terminal.Direction == Direction.Input) ? 0.0 : 1.0);
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (DataItem == null)
		{
			DataItem = this.GetDataItem(CachedDataItemName);
		}
		if (DataItem != null)
		{
			DataItem.AddLinkedDataAccessor(this);
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		SharedDeleting();
	}

	protected override void OnAncestorDeleting(Element ancestor)
	{
		base.OnAncestorDeleting(ancestor);
		if (Diagram.RootDiagram.IsAncestorOf(ancestor))
		{
			SharedDeleting();
		}
	}

	private void SharedDeleting()
	{
		if (DataItem == null)
		{
			return;
		}
		DataItem.RemoveLinkedDataAccessor(this);
		if (!DataItem.DataAccessors.Any() && !DataItem.IsSelfSustaining)
		{
			XamlElement[] items = (from b in DataItem.DPBindings()
				where b.IsDefaultProperty
				select b.Control).ToArray();
			DataItem.Delete();
			items.ForEach((XamlElement c) =>
			{
				c.Delete();
			});
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DataItem", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		if (context.State == ValidationState.PostCommit && Diagram != null && Diagram.RootDiagram != null)
		{
			context.Assert(!string.IsNullOrEmpty(CachedDataItemName), "Must have cache of data item name");
			context.Assert(this.GetParentScope() != null, "data accessor must be under a qualified scope to resolve its DataItem");
			IEnumerable<DataItem> source = from p in this.GetParentScope().Resolve(new QualifiedName(CachedDataItemName))
				where p is DataItem
				select (DataItem)p;
			context.Assert(source.Count() == 1, "name must resolve to a single DataItem");
		}
		return base.CheckModel(context);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		Terminal.Left = 0.0;
		Terminal.Top = 0.0;
		Terminal.Width = Width;
		Terminal.Height = Height;
	}

	public override object GetCurrentValueForTerminal(WireableTerminal terminal)
	{
		return _dataItem.CurrentValue;
	}

	public override object GetDefaultValueForTerminal(WireableTerminal terminal)
	{
		return _dataItem.DefaultValue;
	}

	private void TerminalPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName.Equals("Direction"))
		{
			UpdateTerminalGeometry();
			OnPropertyChanged("Direction");
		}
	}

	public void AddFusedParameters(MergeScriptBuilder builder)
	{
	}

	public void ProcessItem(MergeScriptResolver resolver, IMergeTarget target)
	{
		if (DataItem != null)
		{
			return;
		}
		string originalName = DataItemName;
		ParsedMergeItem parsedMergeItem = resolver.ParsedElements.SingleOrDefault((ParsedMergeItem item) => item.Element is DataItem && ((DataItem)item.Element).Name.ToString() == originalName);
		if (parsedMergeItem == null)
		{
			return;
		}
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(target as Element);
		DataItem dataItem = parsedMergeItem.Element as DataItem;
		if (SelectionTool.TryGetSerializationReason(resolver.Script.MergeData, out var _))
		{
			dataItem.CallDirection = ParameterCallDirection.None;
			dataItem.CallIndex = -1;
		}
		string uniqueName = resolver.GetUniqueName(dataItem.Name.ToString(), new List<IQualifiedScope> { virtualInstrument, virtualInstrument.FrontPanel });
		dataItem.Name = new QualifiedName(uniqueName);
		DataItem = dataItem;
		IEnumerable<DataAccessor> enumerable = resolver.ParsedElements.SelectMany((ParsedMergeItem e) => from d in e.Element.GetSelfAndDescendantsBreadthFirst(null).OfType<DataAccessor>()
			where d.DataItemName == originalName
			select d);
		foreach (DataAccessor item in enumerable)
		{
			item.DataItem = dataItem;
		}
	}

	public static bool SupportsType(IDataType dataType)
	{
		if (dataType.IsArray)
		{
			return dataType.GetElementType() != BuiltinDataType.Void;
		}
		return true;
	}
}
