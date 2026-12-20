using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class Parameter : Element, IStackObject
{
	private LocalStackObject _intermediateStoreLocal;

	internal bool IsPassByReference { get; private set; }

	internal bool IsOutputOnly { get; private set; }

	internal int Position { get; set; }

	internal IDataType ParameterType { get; set; }

	internal ParameterDataItem DataItem { get; set; }

	internal LocalStackObject IntermediateStoreLocal
	{
		get
		{
			if (_intermediateStoreLocal == null)
			{
				_intermediateStoreLocal = new LocalStackObject(ParameterType);
			}
			return _intermediateStoreLocal;
		}
	}

	internal Parameter(Element parent, string name, IEnumerable<Attribute> attributes, IDataType parameterType, bool isPassByReference, bool isOutputOnly)
		: base(parent, name, attributes)
	{
		parent.VerifyArgumentIsNotNull("diagram");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		parameterType.VerifyArgumentIsNotNull("parameterType");
		ParameterType = parameterType;
		IsPassByReference = isPassByReference;
		IsOutputOnly = isOutputOnly;
		if (parent is Glob glob)
		{
			Position = glob.NextParameterPosition - 1;
		}
		else
		{
			Position = ((Diagram)parent).NextParameterPosition - 1;
		}
	}

	private void EmitLdarg(ILGeneratorWrapper generator)
	{
		if (Position < 3)
		{
			OpCode[] array = new OpCode[4]
			{
				OpCodes.Ldarg_0,
				OpCodes.Ldarg_1,
				OpCodes.Ldarg_2,
				OpCodes.Ldarg_3
			};
			generator.Emit(array[Position]);
		}
		else if (Position < 256)
		{
			generator.Emit(OpCodes.Ldarg_S, Position);
		}
		else
		{
			generator.Emit(OpCodes.Ldarg, Position);
		}
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		EmitLdarg(generator);
		if (IsPassByReference)
		{
			generator.EmitLoadIndirect(ParameterType);
		}
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		if (IsPassByReference)
		{
			EmitLdarg(generator);
		}
		else if (Position < 256)
		{
			generator.Emit(OpCodes.Ldarga_S, Position);
		}
		else
		{
			generator.Emit(OpCodes.Ldarga, Position);
		}
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		if (IsPassByReference)
		{
			IntermediateStoreLocal.StoreFromStack(generator);
			EmitLdarg(generator);
			IntermediateStoreLocal.LoadOnStack(generator);
			generator.EmitStoreIndirect(ParameterType);
		}
		else if (Position < 256)
		{
			generator.Emit(OpCodes.Starg_S, Position);
		}
		else
		{
			generator.Emit(OpCodes.Starg, Position);
		}
	}

	public IDataType GetStackType()
	{
		return ParameterType;
	}
}
