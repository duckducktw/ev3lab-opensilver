using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class Wire : Element
{
	private LocalBuilder _local;

	private UnserializedDataContextField _field;

	private UnserializedDataContextField _stagedField;

	public Terminal InputTerminal { get; private set; }

	internal IList<Terminal> OutputTerminals { get; private set; }

	private ILGeneratorWrapper ILGenerator
	{
		get
		{
			if (Parent is Glob glob)
			{
				return glob.ILGenerator;
			}
			return ((Diagram)Parent).ILGenerator;
		}
	}

	private bool IsStorageAllocated
	{
		get
		{
			if (_local == null)
			{
				return _field != null;
			}
			return true;
		}
	}

	internal bool UsesLocalStorage => _field == null;

	internal Wire(Element parent, Terminal inputTerminal)
		: base(parent, "Wire", null)
	{
		OutputTerminals = new List<Terminal>();
		InputTerminal = inputTerminal;
		_local = null;
		_field = null;
		_stagedField = null;
	}

	internal void AllocateStorage()
	{
		if (_stagedField != null)
		{
			_field = _stagedField;
		}
		else
		{
			_local = ILGenerator.DeclareLocal(InputTerminal.TerminalType.CompiledType);
		}
	}

	internal void ShareWireStorage(Wire otherWire)
	{
		_local = otherWire._local;
		_field = otherWire._field;
	}

	public void LoadValueOrReference(ILGeneratorWrapper generator, bool isByReference)
	{
		if (UsesLocalStorage)
		{
			generator.LoadLocal(_local, isByReference);
		}
		else if (isByReference)
		{
			generator.LoadDataContextOntoStack();
			generator.Emit(OpCodes.Ldflda, _field.FieldBuilder);
		}
		else
		{
			_field.LoadOnStack(generator);
		}
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		LoadValueOrReference(generator, isByReference: false);
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		if (!IsStorageAllocated)
		{
			AllocateStorage();
		}
		if (UsesLocalStorage)
		{
			generator.StoreLocal(_local);
		}
		else
		{
			_field.StoreFromStack(generator);
		}
	}

	internal void DetermineUsage()
	{
		bool flag = false;
		Glob parentGlob = InputTerminal.Node.ParentGlob;
		foreach (Terminal outputTerminal in OutputTerminals)
		{
			if (outputTerminal.Node.ParentGlob != parentGlob)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_stagedField = new UnserializedDataContextField(FindParentOfType<VirtualInstrument>(), "wire", InputTerminal.TerminalType);
		}
		AllocateStorage();
	}
}
