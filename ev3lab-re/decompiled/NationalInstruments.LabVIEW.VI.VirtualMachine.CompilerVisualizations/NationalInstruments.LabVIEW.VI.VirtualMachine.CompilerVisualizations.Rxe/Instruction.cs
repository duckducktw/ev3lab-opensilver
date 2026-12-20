using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public class Instruction
{
	private byte[] _ram;

	private RxeOpCode _opcode;

	private RxeConditionCode _conditionCode;

	private int _offset;

	private int _pc;

	private int _opcodeSize;

	private int _arg0;

	private int _arg1;

	private int _argCount;

	private int _nextPc;

	private bool _shortInstruction;

	private static RxeOpCode[] _smallOpcodeMap = new RxeOpCode[4]
	{
		RxeOpCode.Move,
		RxeOpCode.Acquire,
		RxeOpCode.Release,
		RxeOpCode.SubroutineCall
	};

	public RxeOpCode OpCode => _opcode;

	public RxeConditionCode CCode => _conditionCode;

	public int ByteAddress => _pc;

	public int WordAddress => _pc / 2;

	public int InstructionSize => _opcodeSize;

	public int Arg0 => _arg0;

	public int Arg1 => _arg1;

	public int Arg2 => PeekWord(_pc + 6);

	public int ArgCount => _argCount;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "n", Justification = "TODO")]
	public int ArgN(int n)
	{
		return PeekWord(checked(_pc + 2 + n * 2));
	}

	public bool IsHalt()
	{
		if (_opcode != RxeOpCode.FinishClump)
		{
			return _opcode == RxeOpCode.SubroutineReturn;
		}
		return true;
	}

	public Instruction(byte[] ram, int offset, int firstAddress)
	{
		_ram = ram;
		_offset = offset;
		_nextPc = firstAddress;
	}

	public void Advance()
	{
		_pc = _nextPc;
		_nextPc = Decode(_pc);
	}

	public void JumpTo(int address)
	{
		_nextPc = address;
	}

	private short PeekWord(int address)
	{
		int num = _offset + address;
		return (short)((_ram[num + 1] << 8) + _ram[num]);
	}

	private int Decode(int address)
	{
		int num = PeekWord(address);
		_opcodeSize = (num & 0xF000) >> 12;
		if (_opcodeSize == 0)
		{
			Console.WriteLine("_OpSize == 0?>???");
		}
		_conditionCode = (RxeConditionCode)((num & 0x700) >> 8);
		_shortInstruction = (num & 0x800) != 0;
		if (_shortInstruction)
		{
			_shortInstruction = true;
			_opcode = _smallOpcodeMap[(num & 0x700) >> 8];
			if (_opcodeSize == 2)
			{
				_arg0 = num & 0xFF;
				_argCount = 1;
			}
			else
			{
				_arg1 = PeekWord(address + 2);
				_arg0 = _arg1 + (sbyte)(num & 0xFF);
				_argCount = 2;
			}
		}
		else
		{
			_opcode = (RxeOpCode)(num & 0xFF);
			if (_opcodeSize == 14)
			{
				_opcodeSize = PeekWord(address + 2);
				_arg0 = (_argCount = _opcodeSize / 2 - 1);
				_arg1 = PeekWord(address + 4);
			}
			else
			{
				_argCount = _opcodeSize / 2 - 1;
				if (_argCount >= 1)
				{
					_arg0 = PeekWord(address + 2);
					if (_argCount >= 2)
					{
						_arg1 = PeekWord(address + 4);
					}
				}
			}
		}
		return address + _opcodeSize;
	}
}
