using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class CaseDiagram : NestedDiagram
{
	private ObservableCollection<DataRange> _ranges = new ObservableCollection<DataRange>();

	private static string _errorString = "Error";

	private static string _noErrorString = "No Error";

	public new CaseStructure Structure => base.Structure as CaseStructure;

	public string Pattern
	{
		get
		{
			string text = string.Empty;
			if (Structure != null)
			{
				int num = 0;
				foreach (DataRange range in _ranges)
				{
					text += RangeToString(range);
					if (++num != _ranges.Count)
					{
						text += ", ";
					}
				}
				if (Structure.PutDefaultInPattern && this == Structure.DefaultCase && Structure.SelectorType != BuiltinDataType.Boolean)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ", ";
					}
					text += "Default";
				}
			}
			return text;
		}
		set
		{
			string pattern = Pattern;
			if (InternalSetPattern(value))
			{
				TransactionRecruiter.EnlistPropertyItem(this, "Pattern", pattern, Pattern, (string d, TransactionItemCallbackReason _) =>
				{
					InternalSetPattern(d);
				}, TransactionHints.Semantic);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Modeling.DataRange>", Justification = "TODO")]
	public IEnumerable<DataRange> Ranges
	{
		get
		{
			return _ranges;
		}
		set
		{
			new List<DataRange>(_ranges);
			DataRange[] array = _ranges.ToArray();
			foreach (DataRange dataRange in array)
			{
				_ranges.Remove(dataRange);
				TransactionRecruiter.EnlistListItem(this, _ranges, ListChangeTypes.Remove, dataRange, null, 0, TransactionHints.Semantic);
			}
			foreach (DataRange item in value)
			{
				AddRange(item);
			}
			TransactionRecruiter.EnlistPropertyChanged(this, "Pattern");
		}
	}

	public bool IsSelected => Structure.SelectedCase == this;

	public bool IsDefault => Structure.DefaultCase == this;

	public CaseDiagram DuplicateCase()
	{
		int num = Structure.NestedDiagrams.IndexOf(this);
		CloneResult cloneResult = Clone();
		CaseDiagram caseDiagram = cloneResult.Element as CaseDiagram;
		Structure.NestedDiagrams.Insert(num + 1, caseDiagram);
		if (cloneResult.WireDescriptions != null)
		{
			foreach (WireDescription wireDescription in cloneResult.WireDescriptions)
			{
				foreach (WireDescriptionOperation item in wireDescription.Operations.Where((WireDescriptionOperation a) => a.Code == WireDescriptionOpcode.Terminate))
				{
					if (caseDiagram.TryGetWireable(item.WireableId, out var wireable) && wireable is CaseTunnel caseTunnel && caseTunnel.Structure == Structure)
					{
						Terminal terminal = caseTunnel.AddInnerTerminal(caseDiagram);
						item.TerminalId = terminal.Identifier;
					}
				}
				if (!caseDiagram.Children.Contains(wireDescription.Wire))
				{
					caseDiagram.Children.Add(wireDescription.Wire);
				}
				DiagramWireDescriptionContext context = new DiagramWireDescriptionContext(caseDiagram);
				wireDescription.ConnectWireWithoutLayout(context);
				wireDescription.LayoutWireJoints(context);
			}
		}
		return caseDiagram;
	}

	public bool AddRange(DataRange range)
	{
		if (!_ranges.Contains(range))
		{
			_ranges.Add(range);
			TransactionRecruiter.EnlistListItem(this, _ranges, ListChangeTypes.Add, null, range, _ranges.Count - 1, TransactionHints.Semantic);
			TransactionRecruiter.EnlistPropertyChanged(this, "Pattern");
			return true;
		}
		return false;
	}

	public static string[] TokenizePattern(string pattern)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		pattern = pattern.Trim();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		StringBuilder stringBuilder = new StringBuilder();
		using (StringReader stringReader = new StringReader(pattern))
		{
			while (stringReader.Peek() != -1)
			{
				char c = (char)stringReader.Read();
				bool flag6 = stringReader.Peek() == -1;
				if (flag5 && (c != '.' || flag6))
				{
					list2.Add("..");
					if (!flag6)
					{
						flag5 = false;
					}
				}
				if (c == '"')
				{
					flag2 = !flag2;
					flag3 = true;
					flag4 = true;
				}
				else if (!flag2 && c == ',')
				{
					flag4 = true;
					flag = true;
				}
				else if (!flag2 && c == '.' && (flag5 || stringReader.Peek() == 46))
				{
					flag5 = true;
					flag4 = true;
				}
				else
				{
					stringBuilder.Append(c);
				}
				if (flag6)
				{
					flag4 = true;
					flag = true;
				}
				if (flag4)
				{
					string text = stringBuilder.ToString();
					if (!flag3 || flag2)
					{
						text = text.Trim();
					}
					if ((flag3 && !flag2) || !string.IsNullOrEmpty(text))
					{
						list2.Add(text);
					}
					flag3 = false;
					flag4 = false;
					stringBuilder = new StringBuilder();
				}
				if (!flag)
				{
					continue;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				if (Enumerable.Count(list2) > 0)
				{
					foreach (string item2 in list2)
					{
						stringBuilder2.Append(item2);
					}
					string item = stringBuilder2.ToString();
					list.Add(item);
				}
				flag = false;
				list2 = new List<string>();
			}
		}
		return list.ToArray();
	}

	public DataRange ConvertStringToPattern(string pattern)
	{
		IDataType selectorType = Structure.SelectorType;
		if (selectorType == BuiltinDataType.Boolean)
		{
			if (bool.TryParse(pattern, out var result))
			{
				return DataRange.CreateSingleValueRange(result);
			}
		}
		else if (selectorType.IsInteger() || selectorType == BuiltinDataType.String)
		{
			bool flag = pattern.StartsWith("..", StringComparison.OrdinalIgnoreCase);
			bool flag2 = pattern.EndsWith("..", StringComparison.OrdinalIgnoreCase);
			string[] array = pattern.Split(new string[2] { "...", ".." }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Count() >= 1 && array.Count() <= 2)
			{
				object obj = DataRange.ConvertValue(array[0], selectorType);
				if (obj != null)
				{
					if (array.Count() == 1)
					{
						if (flag)
						{
							return DataRange.CreateNegativelyUnboundedRange(obj);
						}
						if (flag2)
						{
							return DataRange.CreatePositivelyUnboundedRange(obj);
						}
						return DataRange.CreateSingleValueRange(obj);
					}
					object obj2 = DataRange.ConvertValue(array[1], selectorType);
					if (obj2 != null)
					{
						return DataRange.CreateBoundedRange(obj, obj2);
					}
				}
			}
		}
		else if (selectorType == BuiltinDataType.FromType(typeof(Error)))
		{
			if (pattern.Equals(_errorString, StringComparison.OrdinalIgnoreCase))
			{
				return DataRange.CreateSingleValueRange(true);
			}
			if (pattern.Equals(_noErrorString, StringComparison.OrdinalIgnoreCase))
			{
				return DataRange.CreateSingleValueRange(false);
			}
		}
		return DataRange.CreateSingleValueRange(pattern);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitCaseDiagram(this);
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

	protected override void OnEveryParentChanged(Element oldParent, ParentChangeReason reason)
	{
		base.OnEveryParentChanged(oldParent, reason);
		CaseStructure caseStructure = oldParent as CaseStructure;
		if (Parent == null)
		{
			caseStructure?.OnEveryDiagramRemoved(this);
		}
	}

	private bool InternalSetPattern(string value)
	{
		bool flag = false;
		bool flag2 = false;
		string[] array = TokenizePattern(value);
		List<DataRange> list = new List<DataRange>(_ranges);
		_ranges.Clear();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (Structure.PutDefaultInPattern && text.Equals("Default", StringComparison.CurrentCultureIgnoreCase))
			{
				flag2 = true;
				continue;
			}
			DataRange item = ConvertStringToPattern(text);
			_ranges.Add(item);
			if (list.Contains(item))
			{
				list.Remove(item);
			}
			else
			{
				flag = true;
			}
		}
		flag |= list.Count != 0;
		if (Structure.PutDefaultInPattern)
		{
			if (flag2 && Structure.DefaultCase != this)
			{
				if (TransactionManager == null || TransactionManager.ShouldBeginTransaction() == BeginTransactionState.AddItemsDirectly)
				{
					Structure.DefaultCase = this;
				}
				flag = true;
			}
			else if (!flag2 && Structure.DefaultCase == this)
			{
				if (TransactionManager == null || TransactionManager.ShouldBeginTransaction() == BeginTransactionState.AddItemsDirectly)
				{
					Structure.DefaultCase = null;
				}
				flag = true;
			}
		}
		return flag;
	}

	public string RangeToString(DataRange range)
	{
		if (Structure != null)
		{
			if (Structure.SelectorType == BuiltinDataType.FromType(typeof(Error)) && range.DataType == BuiltinDataType.Boolean)
			{
				if ((bool)range.LowValue)
				{
					return _errorString;
				}
				return _noErrorString;
			}
			return range.ToString();
		}
		return string.Empty;
	}
}
