using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class StackObjectReference : Node, IStackObject
{
	private static uint _uniqueID;

	internal IStackObject StackObject { get; private set; }

	private StackObjectReference(Element parent, int id, string name, IStackObject stackObject)
		: base(parent, id, name)
	{
		stackObject.VerifyArgumentIsNotNull("stackObject");
		StackObject = stackObject;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Types are useful")]
	public static StackObjectReference CreateStackObjectReference(IStackObject stackObject, string stackObjectName, Element parent)
	{
		stackObject.VerifyArgumentIsNotNull("stackObject");
		parent.VerifyArgumentIsNotNull("parent");
		string name = stackObjectName + "Reference" + GetNextID();
		return new StackObjectReference(parent, int.MinValue, name, stackObject);
	}

	private static uint GetNextID()
	{
		return _uniqueID++;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		if (InputTerminals.Count() == 1)
		{
			Terminal terminal = InputTerminals.First();
			terminal.LoadOnStack(generator);
			StoreFromStack(generator);
		}
		if (OutputTerminals.Count() == 1)
		{
			Terminal terminal2 = OutputTerminals.First();
			if (terminal2 != null && terminal2.IsOutputWired)
			{
				LoadOnStack(generator);
				terminal2.StoreFromStack(generator);
			}
		}
		Compiled = true;
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		StackObject.LoadOnStack(generator);
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		StackObject.LoadReferenceOnStack(generator);
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		StackObject.StoreFromStack(generator);
	}

	public IDataType GetStackType()
	{
		return StackObject.GetStackType();
	}
}
