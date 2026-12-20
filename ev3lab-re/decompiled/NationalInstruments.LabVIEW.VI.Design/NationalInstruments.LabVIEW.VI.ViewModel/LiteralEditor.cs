using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LiteralEditor : ElementBoundsViewModel, IDataTypeEditor
{
	private HashSet<Type> _selectedDataTypes;

	public Literal Literal => (Literal)Element;

	public IDataType DataType
	{
		get
		{
			return GetProperty((Literal e) => e.DataType) as IDataType;
		}
		set
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
			{
				activeTransaction.AddTag(new BasicTag(Literal.DataTypeChangeTag));
				Execute((Literal model) =>
				{
					ChangeModelDataType(model, value);
				});
				activeTransaction.Commit();
			}
			_selectedDataTypes = null;
		}
	}

	public IDataTypeEditor GalleryEditor => this;

	public HashSet<Type> SelectedDataTypes
	{
		get
		{
			if (_selectedDataTypes == null)
			{
				_selectedDataTypes = new HashSet<Type>();
				Execute((Literal model) =>
				{
					_selectedDataTypes.Add(model.DataType.CompiledType);
				});
			}
			return _selectedDataTypes;
		}
	}

	public LiteralEditor(Literal model)
		: base(model)
	{
	}

	public LiteralEditor(IEnumerable<Literal> models)
		: base(models.Cast<Element>())
	{
	}

	public new void AddCommandBindings(UIElement element)
	{
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LiteralChangeToTerminalCommand, HandleChangeToTerminal));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemDataTypeCommand, CommandHelpers.HandleNoop));
	}

	public void ChangeToTerminal(DependencyObject forWho)
	{
		VirtualInstrument vi = VirtualInstrument.GetVirtualInstrument(Literal);
		if (vi == null)
		{
			throw new InvalidOperationException("Cannot change a constant when it is not in a vi.");
		}
		List<Element> terminals = new List<Element>();
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change to Terminal", TransactionPurpose.User))
		{
			Execute((Literal model) =>
			{
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				DataItem dataItem = new DataItem
				{
					DataType = model.DataType,
					DefaultValue = model.Data,
					CurrentValue = model.Data
				};
				string text = model.OutputTerminal.Name;
				if (string.IsNullOrEmpty(text))
				{
					text = "Input";
				}
				dataItem.Name = new QualifiedName(vi.GetUniqueName(text));
				vi.DataItems.Add(dataItem);
				DataAccessor dataAccessor = new DataAccessor
				{
					Direction = Direction.Output,
					DataItem = dataItem,
					Top = model.Top
				};
				Rect bounds = model.Bounds;
				dataAccessor.Left = bounds.Right - dataAccessor.Width;
				model.Parent.Children.Add(dataAccessor);
				dataAccessor.Terminal.ConnectedTerminal = model.OutputTerminal.ConnectedTerminal;
				model.Delete();
				terminals.Add(dataAccessor);
			});
			activeTransaction.Commit();
		}
		if (forWho != null && terminals.Any())
		{
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(forWho);
			if (activeDesigner != null)
			{
				SelectionTool.GetSelectionTool((DependencyObject)(object)activeDesigner)?.SelectItems(terminals);
			}
		}
	}

	public static Literal CreateConstantFromTerminal(WireableTerminal sourceTerminal)
	{
		Literal literal = new Literal();
		object currentValue = sourceTerminal.CurrentValue;
		if (currentValue == null)
		{
			literal.SetDataFromType(sourceTerminal.DataType);
		}
		else
		{
			literal.Data = currentValue;
		}
		SetFacadeOrInterpretationFromType(literal);
		literal.OutputTerminal.Name = sourceTerminal.Name;
		sourceTerminal.Diagram.Children.Add(literal);
		return literal;
	}

	public PropertyTypeCompatibility IsCompatibleType(Type type)
	{
		return PropertyTypeCompatibility.IsCompatible;
	}

	public void SetArrayMinimumRank1()
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			Execute((Literal model) =>
			{
				if (!model.DataType.IsArray)
				{
					IDataType targetType = model.DataType.MakeArrayDataType();
					ChangeModelDataType(model, targetType);
				}
			});
			activeTransaction.Commit();
		}
		_selectedDataTypes = null;
	}

	public void SetArrayRank(int rank)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(Literal.DataTypeChangeTag));
			Execute((Literal model) =>
			{
				IDataType dataType = (model.DataType.IsArray ? model.DataType.GetElementType() : model.DataType);
				IDataType targetType = ((rank == 0) ? dataType : dataType.MakeArrayDataType(rank));
				ChangeModelDataType(model, targetType);
			});
			activeTransaction.Commit();
		}
		_selectedDataTypes = null;
	}

	public void SetElementDataType(IDataType elementType)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(Literal.DataTypeChangeTag));
			Execute((Literal model) =>
			{
				IDataType targetType = elementType;
				if (model.DataType.IsArray)
				{
					targetType = elementType.MakeArrayDataType(model.DataType.GetArrayRank());
				}
				ChangeModelDataType(model, targetType);
			});
			activeTransaction.Commit();
		}
		_selectedDataTypes = null;
	}

	internal static void SetFacadeOrInterpretationFromType(Literal literal)
	{
		if (literal.DataType == BuiltinDataType.Boolean)
		{
			literal.Facade = "BooleanConstantFacade";
		}
		else if (literal.DataType.IsArray)
		{
			literal.Facade = "ArrayConstantFacade";
		}
		else if (literal.DataType == BuiltinDataType.String || literal.DataType.IsNumeric())
		{
			literal.Interpretation = LiteralInterpretation.Exact;
		}
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		if (propertyName.Equals("DataType", StringComparison.CurrentCulture))
		{
			_selectedDataTypes = null;
			NotifyPropertyChanged("DataType");
		}
		base.ViewElementPropertyChanged(sender, propertyName);
	}

	private static void ChangeModelDataType(Literal model, IDataType targetType)
	{
		object obj = LiteralTypeConversionHelpers.ConvertToType(model.Data, model.DataType, targetType, CultureInfo.InvariantCulture);
		if (obj != null)
		{
			model.Data = obj;
		}
		else
		{
			model.SetDataFromType(targetType);
		}
		model.Interpretation = LiteralInterpretation.Exact;
		if (targetType == BuiltinDataType.Boolean)
		{
			model.Facade = "BooleanConstantFacade";
		}
		else if (targetType.IsArray)
		{
			model.Facade = "ArrayConstantFacade";
		}
		else
		{
			model.Facade = string.Empty;
		}
	}

	private void HandleChangeToTerminal(object sender, ExecutedRoutedEventArgs args)
	{
		ChangeToTerminal((DependencyObject)((sender is DependencyObject) ? sender : null));
	}
}
