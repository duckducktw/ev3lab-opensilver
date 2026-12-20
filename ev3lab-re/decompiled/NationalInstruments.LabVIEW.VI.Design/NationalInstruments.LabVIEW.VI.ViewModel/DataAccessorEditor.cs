using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class DataAccessorEditor : ElementBoundsViewModel
{
	private DataItemEditor _dataItemEditor;

	private LinkToItem _linkTo;

	public bool CanFindControls => DataItemEditor.CanFindControls;

	public bool CanFindTerminals => DataAccessors.Where((DataAccessor m) => m.DataItem != null).Any((DataAccessor m) => m.DataItem.DataAccessors.Any((DataAccessor d) => d != m));

	public DataAccessor DataAccessor => (DataAccessor)Element;

	public IEnumerable<DataAccessor> DataAccessors => Elements.Cast<DataAccessor>();

	public DataItem DataItem
	{
		get
		{
			return (DataItem)GetProperty((DataAccessor m) => m.DataItem);
		}
		set
		{
			if (value == null || DataAccessor.State != ContentState.Attached)
			{
				return;
			}
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Data Item", TransactionPurpose.User);
			Execute((DataAccessor model) =>
			{
				model.DataItem = value;
			});
			activeTransaction.Commit();
		}
	}

	public DataItemEditor DataItemEditor
	{
		get
		{
			IEnumerable<DataItem> dataItems = from m in DataAccessors
				where m.DataItem != null
				select m.DataItem;
			if (dataItems.Any() && (_dataItemEditor == null || _dataItemEditor.DataItems.Count() != dataItems.Count() || _dataItemEditor.DataItems.Any((DataItem d) => !dataItems.Contains(d))))
			{
				DataItemEditor = new DataItemEditor(dataItems);
			}
			return _dataItemEditor;
		}
		private set
		{
			_dataItemEditor = value;
			NotifyPropertyChanged("DataItemEditor");
		}
	}

	public ImageSource DirectionSmallImage
	{
		get
		{
			ImageSource smallImageSource = VIDiagramNodeCommands.DataTerminalMakeReadCommand.SmallImageSource;
			if (IsWrite)
			{
				smallImageSource = VIDiagramNodeCommands.DataTerminalMakeWriteCommand.SmallImageSource;
			}
			return smallImageSource;
		}
	}

	public bool IsRead
	{
		get
		{
			return TerminalDirection == DataAccessorDirection.Read;
		}
		set
		{
			if (value)
			{
				ChangeToRead();
			}
			else
			{
				ChangeToWrite();
			}
		}
	}

	public bool IsWrite
	{
		get
		{
			return TerminalDirection == DataAccessorDirection.Write;
		}
		set
		{
			if (value)
			{
				ChangeToWrite();
			}
			else
			{
				ChangeToRead();
			}
		}
	}

	public LinkToItem LinkTo
	{
		get
		{
			if (_linkTo == null)
			{
				_linkTo = GetLinkToItem();
			}
			return _linkTo;
		}
		set
		{
			if (_linkTo != value && value != null && !(value is LinkToPlaceholder))
			{
				value.LinkTo(this);
				_linkTo = value;
				NotifyPropertyChanged("LinkTo");
			}
		}
	}

	public DataAccessorDirection? TerminalDirection
	{
		get
		{
			object property = GetProperty((DataAccessor m) => m.Direction);
			Direction? direction = (Direction?)property;
			DataAccessorDirection? result = null;
			if (direction.HasValue)
			{
				result = DataAccessorDirection.Read;
				if (direction == Direction.Input)
				{
					result = DataAccessorDirection.Write;
				}
			}
			return result;
		}
		set
		{
			Execute((DataAccessor model) =>
			{
				if (value == DataAccessorDirection.Write)
				{
					model.Direction = Direction.Input;
				}
				else
				{
					model.Direction = Direction.Output;
				}
			});
			NotifyPropertyChanged("TerminalDirection");
		}
	}

	public DataAccessorEditor(DataAccessor accessor)
		: base(accessor)
	{
	}

	public DataAccessorEditor(IEnumerable<DataAccessor> accessors)
		: base(accessors.Cast<Element>())
	{
	}

	public new void AddCommandBindings(UIElement element)
	{
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalFindControlsCommand, OnFindControls, OnCanFindControls));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalFindTerminalsCommand, OnFindTerminals, OnCanFindTerminals));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalFindDataItemCommand, OnFindDataItem));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalChangeToConstantCommand, OnChangeToConstant, HandleCanChangeToConstant));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalDuplicateTerminalCommand, HandleDuplicateTerminal));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalMakeReadCommand, OnMakeRead, OnCanMakeRead));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalMakeWriteCommand, OnMakeWrite, OnCanMakeWrite));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemConnectorPaneCommand, CommandHelpers.HandleNoop));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemDataTypeCommand, CommandHelpers.HandleNoop));
	}

	public void ChangeToConstant()
	{
		ICompositionHost host = DataAccessor.File.Host;
		DesignerEditControl editControl = DesignerEditControl.GetActiveDesigner(host);
		List<Element> newItems = new List<Element>();
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change to constant.", TransactionPurpose.User))
		{
			Execute((DataAccessor model) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				Literal literal = null;
				Rect bounds = model.Bounds;
				double right = bounds.Right;
				using (IActiveTransaction activeTransaction2 = model.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User))
				{
					literal = new Literal();
					object obj = model.DataItem.CurrentValue;
					if (obj == null)
					{
						obj = model.DataItem.DefaultValue;
					}
					if (obj == null)
					{
						literal.SetDataFromType(model.DataItem.DataType);
					}
					else
					{
						literal.Data = obj;
					}
					literal.Interpretation = LiteralInterpretation.Exact;
					literal.Top = model.Top;
					literal.Left = model.Left;
					LiteralEditor.SetFacadeOrInterpretationFromType(literal);
					string text = model.DataItemName;
					if (string.IsNullOrEmpty(text))
					{
						text = "Output";
					}
					literal.OutputTerminal.Name = text;
					model.Parent.Children.Add(literal);
					if (model.Direction == Direction.Output)
					{
						literal.OutputTerminal.ConnectedTerminal = model.Terminal.ConnectedTerminal;
					}
					model.Delete();
					activeTransaction2.Commit();
				}
				if (literal.State != ContentState.Attached)
				{
					literal = null;
				}
				else if (editControl != null)
				{
					newItems.Add(literal);
					((UIElement)editControl).UpdateLayout();
					using IActiveTransaction activeTransaction3 = literal.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
					literal.Left = right - literal.Width;
					activeTransaction3.Commit();
				}
			});
			activeTransaction.Commit();
		}
		if (editControl != null && newItems.Any())
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)editControl)?.SelectItems(newItems);
		}
	}

	public void ConnectToDataItem(DataItem newItem)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Connect to a different Data Item.", TransactionPurpose.User);
		Execute((DataAccessor model) =>
		{
			if (model.DataItem != newItem)
			{
				VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(model);
				if (!virtualInstrument.DataItems.Contains(newItem))
				{
					virtualInstrument.DataItems.Add(newItem);
				}
				model.DataItem = newItem;
			}
		});
		activeTransaction.Commit();
	}

	public void DuplicateTerminal()
	{
		List<Element> newItems = new List<Element>();
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(DataAccessor.File.Host);
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)activeDesigner);
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Duplicate Terminal.", TransactionPurpose.User))
		{
			Execute((DataAccessor model) =>
			{
				using IActiveTransaction activeTransaction2 = TransactionManager.BeginTransaction("inner transaction", TransactionPurpose.User);
				DataAccessor item = model.DuplicateDataAccessor();
				newItems.Add(item);
				activeTransaction2.Commit();
			});
			activeTransaction.Commit();
		}
		selectionTool?.SelectItems(newItems);
	}

	public IEnumerable<LinkToItem> GetLinkToItems()
	{
		List<LinkToItem> items = new List<LinkToItem>();
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(DataAccessor);
		if (virtualInstrument != null && virtualInstrument.FrontPanel != null)
		{
			IEnumerable<XamlElement> hierarchicalControlList = virtualInstrument.FrontPanel.GetHierarchicalControlList(includeOwnedItems: false, sortNames: true);
			hierarchicalControlList = hierarchicalControlList.Where((XamlElement c) => !(c.Parent is DataTemplateProxy));
			hierarchicalControlList.Select((XamlElement c) => new LinkToControl(c)).ForEach((LinkToControl item) =>
			{
				items.Add(item);
			});
			IEnumerable<DataItem> enumerable = virtualInstrument.DataItems.Where((DataItem d) => d.DPBindings().Count() != 1);
			if (enumerable.Any())
			{
				items.Add(LinkToPlaceholder.OtherData);
				enumerable.ForEach((DataItem item) =>
				{
					items.Add(new LinkToDataItem(item));
				});
			}
		}
		if (!items.Contains(LinkTo))
		{
			items.Add(LinkTo);
		}
		return items;
	}

	public void SetSingleBinding(XamlElement proxy, PropertyIdentifier propertyIdentifier)
	{
		DataItemDPBinding singleBinding = DataItemEditor.SingleBinding;
		if (singleBinding != null && !(singleBinding.PropertyIdentifier != propertyIdentifier) && singleBinding.Control == proxy)
		{
			return;
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Property Binding", TransactionPurpose.User);
		Execute((DataAccessor model) =>
		{
			DataItem dataItem = proxy.GetDataItemForBoundProperty(propertyIdentifier);
			if (dataItem == null)
			{
				dataItem = new DataItem();
				VirtualInstrument.GetVirtualInstrument(model).DataItems.Add(dataItem);
				dataItem.UpdateDataItemProperties(proxy, propertyIdentifier);
				dataItem.Name = new QualifiedName(dataItem.MakeDefaultName());
				proxy.SetBinding(propertyIdentifier, dataItem);
				dataItem.Name = new QualifiedName(dataItem.MakeDefaultName());
				proxy.SetBinding(propertyIdentifier, dataItem);
			}
			model.DataItem = dataItem;
		});
		activeTransaction.Commit();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		if (DataAccessors.Any() && DataAccessor.State == ContentState.Attached)
		{
			base.ViewElementPropertyChanged(sender, propertyName);
			bool flag = false;
			if (propertyName == "Direction")
			{
				NotifyPropertyChanged("IsRead");
				NotifyPropertyChanged("IsWrite");
				NotifyPropertyChanged("DirectionSmallImage");
			}
			if (propertyName == "DataItem")
			{
				NotifyPropertyChanged("DataItemEditor");
				flag = true;
			}
			if (propertyName == "DataItemName")
			{
				flag = true;
			}
			if (flag)
			{
				_linkTo = GetLinkToItem();
				NotifyPropertyChanged("LinkTo");
			}
			NotifyPropertyChanged(propertyName);
		}
	}

	private void ChangeToRead()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change to Read", TransactionPurpose.User);
		Execute((DataAccessor model) =>
		{
			if (!DefaultChangeReadWrite(model, read: true))
			{
				TerminalDirection = DataAccessorDirection.Read;
			}
		});
		activeTransaction.Commit();
	}

	private void ChangeToWrite()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change to Write", TransactionPurpose.User);
		Execute((DataAccessor model) =>
		{
			if (!DefaultChangeReadWrite(model, read: false))
			{
				TerminalDirection = DataAccessorDirection.Write;
			}
		});
		activeTransaction.Commit();
	}

	private bool DefaultChangeReadWrite(DataAccessor model, bool read)
	{
		IEnumerable<DataItemDPBinding> source = model.DataItem.DPBindings();
		if (!model.DataItem.DataAccessors.Any((DataAccessor d) => d != model) && source.Count() == 1 && source.First().IsDefaultProperty)
		{
			return FrontPanelHelpers.SwitchControlAndIndicator(source.First().Control, !read);
		}
		return false;
	}

	private LinkToItem GetLinkToItem()
	{
		LinkToItem linkToItem = LinkToItem.GetLinkToItem(DataAccessor.DataItem);
		foreach (DataAccessor item in DataAccessors.Skip(1))
		{
			if (linkToItem != LinkToItem.GetLinkToItem(item.DataItem))
			{
				return new LinkToPlaceholder("Multiple items");
			}
		}
		return linkToItem;
	}

	private void OnMakeRead(object sender, ExecutedRoutedEventArgs e)
	{
		IsRead = true;
	}

	private void OnMakeWrite(object sender, ExecutedRoutedEventArgs e)
	{
		IsWrite = true;
	}

	private void OnFindControls(object sender, ExecutedRoutedEventArgs e)
	{
		DataItemEditor.FindControls((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	private void OnFindTerminals(object sender, ExecutedRoutedEventArgs e)
	{
		DataItemEditor.FindTerminals((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	private void OnFindDataItem(object sender, ExecutedRoutedEventArgs e)
	{
		DataItemEditor.FindDataItem((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	private void OnChangeToConstant(object sender, ExecutedRoutedEventArgs e)
	{
		ChangeToConstant();
	}

	private void HandleDuplicateTerminal(object sender, ExecutedRoutedEventArgs e)
	{
		DuplicateTerminal();
	}

	private void OnCanFindControls(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!ModelsAreValid())
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = CanFindControls;
		}
	}

	private void OnCanFindTerminals(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!ModelsAreValid())
		{
			e.CanExecute = false;
		}
		else
		{
			e.CanExecute = CanFindTerminals;
		}
	}

	private void HandleCanChangeToConstant(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!ModelsAreValid())
		{
			e.CanExecute = false;
			return;
		}
		bool flag = true;
		foreach (DataItem item in DataAccessors.Select((DataAccessor model) => model.DataItem))
		{
			flag &= Literal.SupportsType(item.DataType);
		}
		e.CanExecute = flag;
	}

	private void OnCanMakeRead(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!ModelsAreValid())
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = IsRead;
		}
	}

	private void OnCanMakeWrite(object sender, CanExecuteRoutedEventArgs e)
	{
		if (!ModelsAreValid())
		{
			e.CanExecute = false;
			return;
		}
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = IsWrite;
		}
	}
}
