using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using System.Windows;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public class ILGeneratorWrapper
{
	private readonly ILGenerator _generator;

	private readonly IXamlGenerator _xamlGenerator;

	private DataContextLoader _dataContextLoader;

	internal ILGeneratorWrapper(ILGenerator generator, IXamlGenerator xamlGenerator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		_generator = generator;
		_xamlGenerator = xamlGenerator;
	}

	internal void SetDataContextLoader(DataContextLoader dataContextLoader)
	{
		LogicException.Assert(_dataContextLoader == null, "context loader can only be set once");
		_dataContextLoader = dataContextLoader;
	}

	internal void LoadDataContextOntoStack()
	{
		LogicException.Assert(_dataContextLoader != null, "context loader must be set");
		_dataContextLoader.LoadDataContextOntoStack(this);
	}

	internal void LoadConstantOnTheStack(object value)
	{
		LoadConstantOnTheStack(value, (value == null) ? BuiltinDataType.Object : value.GetDataType());
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	internal void LoadConstantOnTheStack(object value, IDataType dataType)
	{
		Type type = dataType.CompiledType;
		if (type.IsEnum)
		{
			type = Enum.GetUnderlyingType(type);
		}
		if ((object)type == typeof(sbyte))
		{
			sbyte b = Convert.ToSByte(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_I4_S, (byte)b);
		}
		else if ((object)type == typeof(short))
		{
			short num = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			if (num >= -1 && num <= 8)
			{
				OpCode[] array = new OpCode[10]
				{
					OpCodes.Ldc_I4_M1,
					OpCodes.Ldc_I4_0,
					OpCodes.Ldc_I4_1,
					OpCodes.Ldc_I4_2,
					OpCodes.Ldc_I4_3,
					OpCodes.Ldc_I4_4,
					OpCodes.Ldc_I4_5,
					OpCodes.Ldc_I4_6,
					OpCodes.Ldc_I4_7,
					OpCodes.Ldc_I4_8
				};
				Emit(array[num + 1]);
			}
			else if (num >= -128 && num <= 127)
			{
				Emit(OpCodes.Ldc_I4_S, (byte)num);
			}
			else
			{
				Emit(OpCodes.Ldc_I4, num);
			}
		}
		else if ((object)type == typeof(int))
		{
			int num2 = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (num2 >= -1 && num2 <= 8)
			{
				OpCode[] array2 = new OpCode[10]
				{
					OpCodes.Ldc_I4_M1,
					OpCodes.Ldc_I4_0,
					OpCodes.Ldc_I4_1,
					OpCodes.Ldc_I4_2,
					OpCodes.Ldc_I4_3,
					OpCodes.Ldc_I4_4,
					OpCodes.Ldc_I4_5,
					OpCodes.Ldc_I4_6,
					OpCodes.Ldc_I4_7,
					OpCodes.Ldc_I4_8
				};
				Emit(array2[num2 + 1]);
			}
			else if (num2 >= -128 && num2 <= 127)
			{
				Emit(OpCodes.Ldc_I4_S, (byte)num2);
			}
			else
			{
				Emit(OpCodes.Ldc_I4, num2);
			}
		}
		else if ((object)type == typeof(long))
		{
			long arg = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_I8, arg);
		}
		else if ((object)type == typeof(byte))
		{
			byte b2 = Convert.ToByte(value, CultureInfo.InvariantCulture);
			if (b2 <= 127)
			{
				Emit(OpCodes.Ldc_I4_S, b2);
			}
			else
			{
				Emit(OpCodes.Ldc_I4, (int)b2);
			}
		}
		else if ((object)type == typeof(ushort))
		{
			ushort num3 = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			short num4 = (short)num3;
			if (num4 >= -1 && num4 <= 8)
			{
				OpCode[] array3 = new OpCode[10]
				{
					OpCodes.Ldc_I4_M1,
					OpCodes.Ldc_I4_0,
					OpCodes.Ldc_I4_1,
					OpCodes.Ldc_I4_2,
					OpCodes.Ldc_I4_3,
					OpCodes.Ldc_I4_4,
					OpCodes.Ldc_I4_5,
					OpCodes.Ldc_I4_6,
					OpCodes.Ldc_I4_7,
					OpCodes.Ldc_I4_8
				};
				Emit(array3[num4 + 1]);
			}
			else if (num3 <= 127)
			{
				Emit(OpCodes.Ldc_I4_S, (byte)num3);
			}
			else
			{
				Emit(OpCodes.Ldc_I4, num3);
			}
		}
		else if ((object)type == typeof(uint))
		{
			uint num5 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			int num6 = (int)num5;
			if (num6 >= -1 && num6 <= 8)
			{
				OpCode[] array4 = new OpCode[10]
				{
					OpCodes.Ldc_I4_M1,
					OpCodes.Ldc_I4_0,
					OpCodes.Ldc_I4_1,
					OpCodes.Ldc_I4_2,
					OpCodes.Ldc_I4_3,
					OpCodes.Ldc_I4_4,
					OpCodes.Ldc_I4_5,
					OpCodes.Ldc_I4_6,
					OpCodes.Ldc_I4_7,
					OpCodes.Ldc_I4_8
				};
				Emit(array4[num6 + 1]);
			}
			else if (num6 >= -128 && num6 <= 127)
			{
				Emit(OpCodes.Ldc_I4_S, (byte)num5);
			}
			else
			{
				Emit(OpCodes.Ldc_I4, (int)num5);
			}
		}
		else if ((object)type == typeof(ulong))
		{
			ulong arg2 = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_I8, (long)arg2);
		}
		else if ((object)type == typeof(float))
		{
			float arg3 = Convert.ToSingle(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_R4, arg3);
		}
		else if ((object)type == typeof(double))
		{
			double arg4 = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_R8, arg4);
		}
		else if ((object)type == typeof(string))
		{
			string arg5 = Convert.ToString(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldstr, arg5);
		}
		else if ((object)type == typeof(char))
		{
			char arg6 = Convert.ToChar(value, CultureInfo.InvariantCulture);
			Emit(OpCodes.Ldc_I4, arg6);
		}
		else if ((object)type == typeof(bool))
		{
			Emit(Convert.ToBoolean(value, CultureInfo.InvariantCulture) ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
		}
		else if (type.IsArray)
		{
			Array array5 = value as Array;
			Type elementType = type.GetElementType();
			if (array5.Rank == 1)
			{
				LoadConstantOnTheStack(array5.Length);
				Emit(OpCodes.Newarr, elementType);
			}
			else
			{
				ConstructorInfo arrayConstructor = GetArrayConstructor(type);
				for (int i = 0; i < array5.Rank; i++)
				{
					LoadConstantOnTheStack(array5.GetLength(i));
				}
				Emit(OpCodes.Newobj, arrayConstructor);
			}
			IEnumerator enumerator = array5.GetEnumerator();
			bool flag = true;
			while (enumerator.MoveNext())
			{
				if (!IsCLRDefaultData(enumerator.Current, elementType))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			MethodInfo method = type.GetMethod("Set", BindingFlags.Instance | BindingFlags.Public);
			LocalBuilder local = DeclareLocal(type);
			StoreLocal(local);
			int[] array6 = new int[array5.Rank];
			foreach (object item in array5)
			{
				if (!IsCLRDefaultData(item, elementType))
				{
					LoadLocalByValue(local);
					int[] array7 = array6;
					foreach (int num7 in array7)
					{
						LoadConstantOnTheStack(num7);
					}
					LoadConstantOnTheStack(item);
					if (array5.Rank == 1)
					{
						Emit(OpCodes.Stelem, elementType);
					}
					else
					{
						EmitCall(method);
					}
				}
				IncrementMultiDimensionalIndex(array6, array5);
			}
			LoadLocalByValue(local);
		}
		else
		{
			bool flag2 = false;
			string value2 = ((_xamlGenerator != null) ? _xamlGenerator.Generate(value, type) : null);
			if (!string.IsNullOrEmpty(value2))
			{
				LoadConstantOnTheStack(value2);
				MethodInfo method2 = typeof(ExecutionHelper).GetMethod("XamlLoadInUI");
				EmitCall(method2);
				ConvertStackValue(BuiltinDataType.Object, dataType);
				flag2 = true;
			}
			if (!flag2)
			{
				IsCLRDefaultData(value, type);
				EmitLoadDefaultValue(dataType);
			}
		}
	}

	internal static bool IsCLRDefaultData<T>(T data, Type dataType)
	{
		if (dataType.IsValueType)
		{
			return object.Equals(data, Activator.CreateInstance(dataType));
		}
		return data == null;
	}

	private static void IncrementMultiDimensionalIndex(int[] index, Array array)
	{
		int num = index.Length;
		while (--num >= 0 && ++index[num] >= array.GetLength(num))
		{
			index[num] = 0;
		}
	}

	internal LocalBuilder DeclareLocal(Type type)
	{
		return _generator.DeclareLocal(type);
	}

	internal virtual Label DefineLabel()
	{
		return _generator.DefineLabel();
	}

	internal void StoreLocal(LocalBuilder local)
	{
		if (local.LocalIndex < 4)
		{
			OpCode[] array = new OpCode[4]
			{
				OpCodes.Stloc_0,
				OpCodes.Stloc_1,
				OpCodes.Stloc_2,
				OpCodes.Stloc_3
			};
			Emit(array[local.LocalIndex]);
		}
		else if (local.LocalIndex < 256)
		{
			Emit(OpCodes.Stloc_S, local);
		}
		else
		{
			Emit(OpCodes.Stloc, local);
		}
	}

	internal void LoadLocal(LocalBuilder local, bool isByReference)
	{
		if (isByReference)
		{
			LoadLocalByReference(local);
		}
		else
		{
			LoadLocalByValue(local);
		}
	}

	internal void LoadLocalByReference(LocalBuilder local)
	{
		if (local.LocalIndex < 256)
		{
			Emit(OpCodes.Ldloca_S, local);
		}
		else
		{
			Emit(OpCodes.Ldloca, local);
		}
	}

	internal void LoadLocalByValue(LocalBuilder local)
	{
		if (local.LocalIndex < 4)
		{
			OpCode[] array = new OpCode[4]
			{
				OpCodes.Ldloc_0,
				OpCodes.Ldloc_1,
				OpCodes.Ldloc_2,
				OpCodes.Ldloc_3
			};
			Emit(array[local.LocalIndex]);
		}
		else if (local.LocalIndex < 256)
		{
			Emit(OpCodes.Ldloc_S, local);
		}
		else
		{
			Emit(OpCodes.Ldloc, local);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal void ConvertStackValue(IDataType typeOnStack, IDataType desiredType)
	{
		if (!desiredType.IsAssignableFrom(typeOnStack))
		{
			if (typeOnStack.FullName == "System.Object")
			{
				if (desiredType.IsValueType)
				{
					Emit(OpCodes.Unbox_Any, desiredType.CompiledType);
				}
				else
				{
					Emit(OpCodes.Isinst, desiredType.CompiledType);
				}
			}
			else if (desiredType.IsArray)
			{
				GenConvertArray(typeOnStack, desiredType);
			}
			else if (typeOnStack.IsPrimitive && desiredType.IsPrimitive)
			{
				switch (desiredType.FullName)
				{
				case "System.Single":
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_R_Un);
					}
					Emit(OpCodes.Conv_R4);
					break;
				case "System.Double":
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_R_Un);
					}
					Emit(OpCodes.Conv_R8);
					break;
				case "System.SByte":
				{
					Label label6 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToInt(typeOnStack, -128, 127, label6);
					}
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_U1);
					}
					else
					{
						Emit(OpCodes.Conv_I1);
					}
					MarkLabel(label6);
					break;
				}
				case "System.Int16":
				{
					Label label3 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToInt(typeOnStack, -32768, 32767, label3);
					}
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_U2);
					}
					else
					{
						Emit(OpCodes.Conv_I2);
					}
					MarkLabel(label3);
					break;
				}
				case "System.Boolean":
				case "System.Int32":
				{
					Label label8 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToInt(typeOnStack, int.MinValue, int.MaxValue, label8);
					}
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_U4);
					}
					else
					{
						Emit(OpCodes.Conv_I4);
					}
					MarkLabel(label8);
					break;
				}
				case "System.Int64":
				{
					Label label5 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToInt64(typeOnStack, label5);
					}
					if (typeOnStack.IsUnsignedInteger())
					{
						Emit(OpCodes.Conv_U8);
					}
					else
					{
						Emit(OpCodes.Conv_I8);
					}
					MarkLabel(label5);
					break;
				}
				case "System.Byte":
				{
					Label label2 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToUInt(typeOnStack, 255u, label2);
					}
					if (typeOnStack.IsSignedInteger())
					{
						Emit(OpCodes.Conv_I1);
					}
					else
					{
						Emit(OpCodes.Conv_U1);
					}
					MarkLabel(label2);
					break;
				}
				case "System.Char":
				case "System.UInt16":
				{
					Label label4 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToUInt(typeOnStack, 65535u, label4);
					}
					if (typeOnStack.IsSignedInteger())
					{
						Emit(OpCodes.Conv_I2);
					}
					else
					{
						Emit(OpCodes.Conv_U2);
					}
					MarkLabel(label4);
					break;
				}
				case "System.UInt32":
				{
					Label label7 = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToUInt(typeOnStack, uint.MaxValue, label7);
					}
					if (typeOnStack.IsSignedInteger())
					{
						Emit(OpCodes.Conv_I4);
					}
					else
					{
						Emit(OpCodes.Conv_U4);
					}
					MarkLabel(label7);
					break;
				}
				case "System.UInt64":
				{
					Label label = DefineLabel();
					if (typeOnStack == BuiltinDataType.Double || typeOnStack == BuiltinDataType.Single)
					{
						GenFloatToUInt64(typeOnStack, label);
					}
					if (typeOnStack.IsSignedInteger())
					{
						Emit(OpCodes.Conv_I8);
					}
					else
					{
						Emit(OpCodes.Conv_U8);
					}
					MarkLabel(label);
					break;
				}
				default:
					throw new ArgumentException("Unexpected conversion: " + typeOnStack.FullName + " to " + desiredType.FullName);
				}
			}
			else
			{
				MethodInfo methodInfo = FindConversionBetweenTypes(typeOnStack, desiredType);
				if ((object)methodInfo == null)
				{
					throw new ArgumentException("Unexpected conversion: " + typeOnStack.FullName + " to " + desiredType.FullName);
				}
				EmitCall(methodInfo);
			}
		}
		else
		{
			if (!(desiredType.FullName == "System.Object"))
			{
				return;
			}
			if (typeOnStack.IsValueType)
			{
				Emit(OpCodes.Box, typeOnStack.CompiledType);
			}
			else if (typeOnStack.IsArray)
			{
				Label arg = DefineLabel();
				Emit(OpCodes.Dup);
				Emit(OpCodes.Brtrue, arg);
				Emit(OpCodes.Pop);
				LocalStackObject localStackObject = new LocalStackObject(typeOnStack);
				int arrayRank = typeOnStack.GetArrayRank();
				ConstantStackObject constantStackObject = new ConstantStackObject(0);
				ConstantStackObject[] array = new ConstantStackObject[arrayRank];
				for (int i = 0; i < arrayRank; i++)
				{
					array[i] = constantStackObject;
				}
				EmitAllocateArray(localStackObject, array);
				localStackObject.LoadOnStack(this);
				MarkLabel(arg);
			}
		}
	}

	private void GenConvertArray(IDataType typeOnStack, IDataType desiredType)
	{
		LogicException.Assert(desiredType.GetArrayRank() == typeOnStack.GetArrayRank(), "Cannot convert arrays of different rank.");
		IDataType elementType = typeOnStack.GetElementType();
		IDataType elementType2 = desiredType.GetElementType();
		LocalStackObject localStackObject = new LocalStackObject(typeOnStack);
		LocalStackObject localStackObject2 = new LocalStackObject(desiredType);
		Label arg = DefineLabel();
		Label arg2 = DefineLabel();
		localStackObject.StoreFromStack(this);
		localStackObject.LoadOnStack(this);
		Emit(OpCodes.Brfalse, arg);
		int arrayRank = desiredType.GetArrayRank();
		LocalStackObject[] array = new LocalStackObject[arrayRank];
		for (int i = 0; i < arrayRank; i++)
		{
			array[i] = new LocalStackObject(BuiltinDataType.Int32);
			EmitGetLength(localStackObject, i, checkForNull: false);
			array[i].StoreFromStack(this);
		}
		EmitAllocateArray(localStackObject2, array);
		if (elementType2.IsSubclassOf(elementType) || ((elementType2.IsInteger() || elementType2.IsFloatingPoint()) && elementType2.SizeOfNumericType() >= elementType.SizeOfNumericType() && (elementType2.IsUnsignedInteger() == elementType.IsUnsignedInteger() || (elementType.IsUnsignedInteger() && elementType2.SizeOfNumericType() > elementType.SizeOfNumericType()))))
		{
			MethodInfo method = typeof(Array).GetMethod("Copy", new Type[3]
			{
				typeof(Array),
				typeof(Array),
				typeof(int)
			});
			localStackObject.LoadOnStack(this);
			localStackObject2.LoadOnStack(this);
			EmitArrayLength(localStackObject, default);
			EmitCall(method);
		}
		else
		{
			EmitArrayLoopBegin(typeOnStack, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
			localStackObject2.LoadOnStack(this);
			LocalStackObject[] array2 = loopCounts;
			foreach (LocalStackObject localStackObject3 in array2)
			{
				localStackObject3.LoadOnStack(this);
			}
			EmitArrayLoadAndIndex(localStackObject, loopCounts);
			ConvertStackValue(typeOnStack.GetElementType(), desiredType.GetElementType());
			EmitArrayStore(localStackObject2.GetStackType());
			EmitArrayLoopEnd(typeOnStack, array, loopBeginLabels, loopEndLabels, loopCounts);
		}
		localStackObject2.LoadOnStack(this);
		Emit(OpCodes.Br_S, arg2);
		MarkLabel(arg);
		Emit(OpCodes.Ldnull);
		MarkLabel(arg2);
	}

	private void GenFloatToInt(IDataType typeOnStack, int minValue, int maxValue, Label done)
	{
		LocalBuilder local = DeclareLocal(typeOnStack.CompiledType);
		Label arg = DefineLabel();
		Label arg2 = DefineLabel();
		Label arg3 = DefineLabel();
		StoreLocal(local);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, (float)minValue);
		EmitTypedOp(OpCodes.Bgt, arg, typeOnStack);
		LoadLocalByValue(local);
		EmitCall(typeOnStack.CompiledType.GetMethod("IsNaN", new Type[1] { typeOnStack.CompiledType }));
		Emit(OpCodes.Brtrue, arg3);
		Emit(OpCodes.Ldc_I4, minValue);
		Emit(OpCodes.Br, done);
		MarkLabel(arg3);
		Emit(OpCodes.Ldc_I4_0);
		Emit(OpCodes.Br, done);
		MarkLabel(arg);
		LoadLocalByValue(local);
		if ((double)maxValue == (double)(float)maxValue || typeOnStack == BuiltinDataType.Single)
		{
			Emit(OpCodes.Ldc_R4, (float)maxValue);
		}
		else
		{
			Emit(OpCodes.Ldc_R8, (double)maxValue);
		}
		EmitTypedOp(OpCodes.Blt, arg2, typeOnStack);
		Emit(OpCodes.Ldc_I4, maxValue);
		Emit(OpCodes.Br, done);
		MarkLabel(arg2);
		LoadLocalByValue(local);
		ConvertStackValue(typeOnStack, BuiltinDataType.Double);
		MethodInfo method = typeof(System.Math).GetMethod("Round", new Type[1] { typeof(double) });
		EmitCall(method);
	}

	private void GenFloatToUInt(IDataType typeOnStack, uint maxValue, Label done)
	{
		LocalBuilder local = DeclareLocal(typeOnStack.CompiledType);
		Label arg = DefineLabel();
		Label arg2 = DefineLabel();
		StoreLocal(local);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, 0f);
		EmitTypedOp(OpCodes.Bgt, arg, typeOnStack);
		Emit(OpCodes.Ldc_I4_0);
		Emit(OpCodes.Br, done);
		MarkLabel(arg);
		LoadLocalByValue(local);
		if ((double)maxValue == (double)(float)maxValue || typeOnStack == BuiltinDataType.Single)
		{
			Emit(OpCodes.Ldc_R4, (float)maxValue);
		}
		else
		{
			Emit(OpCodes.Ldc_R8, (double)maxValue);
		}
		EmitTypedOp(OpCodes.Blt, arg2, typeOnStack);
		Emit(OpCodes.Ldc_I4, (int)maxValue);
		Emit(OpCodes.Br, done);
		MarkLabel(arg2);
		LoadLocalByValue(local);
		ConvertStackValue(typeOnStack, BuiltinDataType.Double);
		MethodInfo method = typeof(System.Math).GetMethod("Round", new Type[1] { typeof(double) });
		EmitCall(method);
	}

	private void GenFloatToInt64(IDataType typeOnStack, Label done)
	{
		LocalBuilder local = DeclareLocal(typeOnStack.CompiledType);
		Label arg = DefineLabel();
		Label arg2 = DefineLabel();
		Label arg3 = DefineLabel();
		StoreLocal(local);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, -9.223372E+18f);
		EmitTypedOp(OpCodes.Bgt, arg, typeOnStack);
		LoadLocalByValue(local);
		EmitCall(typeOnStack.CompiledType.GetMethod("IsNaN", new Type[1] { typeOnStack.CompiledType }));
		Emit(OpCodes.Brtrue, arg3);
		Emit(OpCodes.Ldc_I8, long.MinValue);
		Emit(OpCodes.Br, done);
		MarkLabel(arg3);
		Emit(OpCodes.Ldc_I8, 0L);
		Emit(OpCodes.Br, done);
		MarkLabel(arg);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, 9.223372E+18f);
		EmitTypedOp(OpCodes.Blt, arg2, typeOnStack);
		Emit(OpCodes.Ldc_I8, long.MaxValue);
		Emit(OpCodes.Br, done);
		MarkLabel(arg2);
		LoadLocalByValue(local);
		ConvertStackValue(typeOnStack, BuiltinDataType.Double);
		MethodInfo method = typeof(System.Math).GetMethod("Round", new Type[1] { typeof(double) });
		EmitCall(method);
	}

	private void GenFloatToUInt64(IDataType typeOnStack, Label done)
	{
		LocalBuilder local = DeclareLocal(typeOnStack.CompiledType);
		Label arg = DefineLabel();
		Label arg2 = DefineLabel();
		StoreLocal(local);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, 0f);
		EmitTypedOp(OpCodes.Bgt, arg, typeOnStack);
		Emit(OpCodes.Ldc_I8, 0L);
		Emit(OpCodes.Br, done);
		MarkLabel(arg);
		LoadLocalByValue(local);
		Emit(OpCodes.Ldc_R4, 1.8446744E+19f);
		EmitTypedOp(OpCodes.Blt, arg2, typeOnStack);
		Emit(OpCodes.Ldc_I8, -1L);
		Emit(OpCodes.Br, done);
		MarkLabel(arg2);
		LoadLocalByValue(local);
		ConvertStackValue(typeOnStack, BuiltinDataType.Double);
		MethodInfo method = typeof(System.Math).GetMethod("Round", new Type[1] { typeof(double) });
		EmitCall(method);
	}

	internal static MethodInfo FindConversionBetweenTypes(IDataType sourceType, IDataType destinationType)
	{
		MethodInfo[] methods = sourceType.CompiledType.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == "op_Implicit" && (object)methodInfo.ReturnType == destinationType.CompiledType && methodInfo.GetParameters().Length == 1 && (object)methodInfo.GetParameters()[0].ParameterType == sourceType.CompiledType)
			{
				return methodInfo;
			}
		}
		MethodInfo[] methods2 = destinationType.CompiledType.GetMethods();
		foreach (MethodInfo methodInfo2 in methods2)
		{
			if (methodInfo2.Name == "op_Implicit" && (object)methodInfo2.ReturnType == destinationType.CompiledType && methodInfo2.GetParameters().Length == 1 && (object)methodInfo2.GetParameters()[0].ParameterType == sourceType.CompiledType)
			{
				return methodInfo2;
			}
		}
		return null;
	}

	internal LocalStackObject EmitGetCurrentRunContext()
	{
		MethodInfo method = typeof(ExecutionContextManager).GetMethod("GetCurrentRunContext");
		LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.FromType(typeof(RunContext)));
		EmitCall(method);
		localStackObject.StoreFromStack(this);
		return localStackObject;
	}

	internal void EmitAbortCheck(LocalStackObject runContext)
	{
		MethodInfo getMethod = typeof(RunContext).GetProperty("Aborting").GetGetMethod();
		ConstructorInfo constructor = typeof(AbortVIException).GetConstructor(new Type[0]);
		Label arg = DefineLabel();
		runContext.LoadOnStack(this);
		EmitCall(getMethod);
		Emit(OpCodes.Brfalse_S, arg);
		Emit(OpCodes.Newobj, constructor);
		Emit(OpCodes.Throw);
		MarkLabel(arg);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be used in the future")]
	internal void EmitDebugWriteLine(string message)
	{
		message.VerifyArgumentIsNotNullOrEmpty("message");
		MethodInfo method = typeof(Debug).GetMethod("WriteLine", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string) }, null);
		Emit(OpCodes.Ldstr, message);
		EmitCall(method);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be used in the future")]
	internal void EmitMessageBox(string message)
	{
		message.VerifyArgumentIsNotNullOrEmpty("message");
		MethodInfo method = typeof(MessageBox).GetMethod("Show", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string) }, null);
		Emit(OpCodes.Ldstr, message);
		EmitCall(method);
		Emit(OpCodes.Pop);
	}

	internal void EmitWait(int milliSeconds)
	{
		MethodInfo method = typeof(Thread).GetMethod("Sleep", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(int) }, null);
		Emit(OpCodes.Ldc_I4, milliSeconds);
		EmitCall(method);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IComparable", Justification = "TODO")]
	internal LocalStackObject EmitCompare(IStackObject xTerm, IStackObject yTerm)
	{
		Type compiledType = xTerm.GetStackType().CompiledType;
		LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
		if (compiledType.Equals(typeof(string)))
		{
			MethodInfo method = compiledType.GetMethod("CompareOrdinal", new Type[2]
			{
				typeof(string),
				typeof(string)
			});
			xTerm.LoadOnStack(this);
			yTerm.LoadOnStack(this);
			EmitCall(method);
			localStackObject.StoreFromStack(this);
		}
		else
		{
			Type type = compiledType.GetInterfaces().FirstOrDefault((Type type2) => type2.IsGenericType && (object)type2.GetGenericTypeDefinition() == typeof(IComparable<>) && (object)type2.GetGenericArguments()[0] == compiledType);
			if ((object)type == null)
			{
				type = compiledType.GetInterfaces().FirstOrDefault((Type type2) => (object)type2 == typeof(IComparable));
				if ((object)type == null)
				{
					throw new CompileException("Attempting to compare type " + compiledType.FullName + " that does not implement IComparable.");
				}
			}
			MethodInfo interfaceMethod = GetInterfaceMethod(compiledType, type, "CompareTo");
			Label arg = DefineLabel();
			Label arg2 = DefineLabel();
			if (!compiledType.IsValueType)
			{
				Emit(OpCodes.Ldc_I4_0);
				localStackObject.StoreFromStack(this);
				xTerm.LoadOnStack(this);
				Emit(OpCodes.Brfalse_S, arg);
			}
			EmitMethodCall(BuiltinMethodInfo.FromMethodInfo(interfaceMethod), null, new IStackObject[2] { xTerm, yTerm }, loadDataContext: false);
			localStackObject.StoreFromStack(this);
			if (!compiledType.IsValueType)
			{
				Emit(OpCodes.Br_S, arg2);
				MarkLabel(arg);
				yTerm.LoadOnStack(this);
				Emit(OpCodes.Brfalse_S, arg2);
				Emit(OpCodes.Ldc_I4_M1);
				localStackObject.StoreFromStack(this);
				MarkLabel(arg2);
			}
		}
		return localStackObject;
	}

	internal void EmitLoadDefaultValue(IDataType type)
	{
		if (type.IsPrimitive)
		{
			LoadConstantOnTheStack(0, type);
			return;
		}
		if (type == BuiltinDataType.String)
		{
			LoadConstantOnTheStack(string.Empty);
			return;
		}
		if (type.IsClass)
		{
			Emit(OpCodes.Ldnull);
			return;
		}
		Type compiledType = type.CompiledType;
		LocalBuilder arg = DeclareLocal(compiledType);
		Emit(OpCodes.Ldloca, arg);
		Emit(OpCodes.Initobj, compiledType);
		Emit(OpCodes.Ldloc, arg);
	}

	internal void EmitStoreIndirect(IDataType type)
	{
		type.VerifyArgumentIsNotNull("type");
		OpCode opcode;
		if (type == BuiltinDataType.SByte || type == BuiltinDataType.Byte || type == BuiltinDataType.Boolean)
		{
			opcode = OpCodes.Stind_I1;
		}
		else if (type == BuiltinDataType.Int16 || type == BuiltinDataType.UInt16)
		{
			opcode = OpCodes.Stind_I2;
		}
		else if (type == BuiltinDataType.Int32 || type == BuiltinDataType.UInt32)
		{
			opcode = OpCodes.Stind_I4;
		}
		else if (type == BuiltinDataType.Int64 || type == BuiltinDataType.UInt64)
		{
			opcode = OpCodes.Stind_I8;
		}
		else if (type == BuiltinDataType.Single)
		{
			opcode = OpCodes.Stind_R4;
		}
		else if (type == BuiltinDataType.Double)
		{
			opcode = OpCodes.Stind_R8;
		}
		else
		{
			if (type.IsValueType)
			{
				Emit(OpCodes.Stobj, type.CompiledType);
				return;
			}
			opcode = OpCodes.Stind_Ref;
		}
		Emit(opcode);
	}

	internal void EmitLoadIndirect(IDataType type)
	{
		type.VerifyArgumentIsNotNull("type");
		OpCode opcode;
		if (type == BuiltinDataType.SByte || type == BuiltinDataType.Boolean)
		{
			opcode = OpCodes.Ldind_I1;
		}
		else if (type == BuiltinDataType.Int16)
		{
			opcode = OpCodes.Ldind_I2;
		}
		else if (type == BuiltinDataType.Int32)
		{
			opcode = OpCodes.Ldind_I4;
		}
		else if (type == BuiltinDataType.Int64 || type == BuiltinDataType.UInt64)
		{
			opcode = OpCodes.Ldind_I8;
		}
		else if (type == BuiltinDataType.Single)
		{
			opcode = OpCodes.Ldind_R4;
		}
		else if (type == BuiltinDataType.Double)
		{
			opcode = OpCodes.Ldind_R8;
		}
		else if (type == BuiltinDataType.Byte)
		{
			opcode = OpCodes.Ldind_U1;
		}
		else if (type == BuiltinDataType.UInt16)
		{
			opcode = OpCodes.Ldind_U2;
		}
		else if (type == BuiltinDataType.UInt32)
		{
			opcode = OpCodes.Ldind_U4;
		}
		else
		{
			if (type.IsValueType)
			{
				Emit(OpCodes.Ldobj, type.CompiledType);
				return;
			}
			opcode = OpCodes.Ldind_Ref;
		}
		Emit(opcode);
	}

	internal void EmitArrayLength(IStackObject array, Label nullArrayLabel)
	{
		if (nullArrayLabel != default(Label))
		{
			array.LoadOnStack(this);
			Emit(OpCodes.Brfalse, nullArrayLabel);
		}
		if (array.GetStackType().GetArrayRank() == 1)
		{
			array.LoadOnStack(this);
			Emit(OpCodes.Ldlen);
			Emit(OpCodes.Conv_I4);
		}
		else
		{
			array.LoadOnStack(this);
			MethodInfo getMethod = typeof(Array).GetProperty("Length").GetGetMethod();
			EmitCall(getMethod);
		}
	}

	internal void EmitGetLength(IStackObject array, int dimension, bool checkForNull)
	{
		LogicException.Assert(dimension < array.GetStackType().GetArrayRank());
		Label arg = default;
		if (checkForNull)
		{
			Label arg2 = DefineLabel();
			arg = DefineLabel();
			array.LoadOnStack(this);
			Emit(OpCodes.Brtrue_S, arg2);
			Emit(OpCodes.Ldc_I4_0);
			Emit(OpCodes.Br_S, arg);
			MarkLabel(arg2);
		}
		if (array.GetStackType().GetArrayRank() == 1)
		{
			EmitArrayLength(array, default);
		}
		else
		{
			MethodInfo method = typeof(Array).GetMethod("GetLength", BindingFlags.Instance | BindingFlags.Public);
			array.LoadOnStack(this);
			LoadConstantOnTheStack(dimension);
			EmitCall(method);
		}
		if (checkForNull)
		{
			MarkLabel(arg);
		}
	}

	internal void EmitAllocateArray(IStackObject array, params IStackObject[] dimLengths)
	{
		int arrayRank = array.GetStackType().GetArrayRank();
		LogicException.Assert(arrayRank == dimLengths.Length);
		if (arrayRank == 1)
		{
			dimLengths[0].LoadOnStack(this);
			Emit(OpCodes.Newarr, array.GetStackType().GetElementType().CompiledType);
		}
		else
		{
			for (int i = 0; i < arrayRank; i++)
			{
				dimLengths[i].LoadOnStack(this);
			}
			Emit(OpCodes.Newobj, GetArrayConstructor(array.GetStackType().CompiledType));
		}
		array.StoreFromStack(this);
	}

	internal void EmitArrayClone(IStackObject array)
	{
		MethodInfo method = array.GetStackType().CompiledType.GetMethod("Clone", BindingFlags.Instance | BindingFlags.Public);
		array.LoadOnStack(this);
		EmitCall(method);
		Emit(OpCodes.Castclass, array.GetStackType().CompiledType);
	}

	internal void EmitArrayIndex(IDataType arrayType)
	{
		if (arrayType.GetArrayRank() == 1)
		{
			IDataType elementType = arrayType.GetElementType();
			Type compiledType = elementType.CompiledType;
			switch (elementType.TypeCode)
			{
			case TypeCode.SByte:
				Emit(OpCodes.Ldelem_I1);
				break;
			case TypeCode.Byte:
				Emit(OpCodes.Ldelem_U1);
				break;
			case TypeCode.Int16:
				Emit(OpCodes.Ldelem_I2);
				break;
			case TypeCode.UInt16:
				Emit(OpCodes.Ldelem_U2);
				break;
			case TypeCode.Int32:
				Emit(OpCodes.Ldelem_I4);
				break;
			case TypeCode.UInt32:
				Emit(OpCodes.Ldelem_U4);
				break;
			case TypeCode.Int64:
			case TypeCode.UInt64:
				Emit(OpCodes.Ldelem_I8);
				break;
			case TypeCode.Single:
				Emit(OpCodes.Ldelem_R4);
				break;
			case TypeCode.Double:
				Emit(OpCodes.Ldelem_R8);
				break;
			case TypeCode.Object:
				if ((object)compiledType == typeof(object))
				{
					Emit(OpCodes.Ldelem_Ref);
				}
				else
				{
					Emit(OpCodes.Ldelem, compiledType);
				}
				break;
			default:
				Emit(OpCodes.Ldelem, compiledType);
				break;
			}
		}
		else
		{
			MethodInfo method = arrayType.CompiledType.GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
			EmitCall(method);
		}
	}

	internal void EmitArrayLoadAndIndex(IStackObject array, IEnumerable<IStackObject> indices)
	{
		array.LoadOnStack(this);
		foreach (IStackObject index in indices)
		{
			index.LoadOnStack(this);
		}
		EmitArrayIndex(array.GetStackType());
	}

	internal void EmitArrayStore(IDataType arrayType)
	{
		if (arrayType.GetArrayRank() == 1)
		{
			IDataType elementType = arrayType.GetElementType();
			Type compiledType = elementType.CompiledType;
			switch (elementType.TypeCode)
			{
			case TypeCode.SByte:
			case TypeCode.Byte:
				Emit(OpCodes.Stelem_I1);
				break;
			case TypeCode.Int16:
			case TypeCode.UInt16:
				Emit(OpCodes.Stelem_I2);
				break;
			case TypeCode.Int32:
			case TypeCode.UInt32:
				Emit(OpCodes.Stelem_I4);
				break;
			case TypeCode.Int64:
			case TypeCode.UInt64:
				Emit(OpCodes.Stelem_I8);
				break;
			case TypeCode.Single:
				Emit(OpCodes.Stelem_R4);
				break;
			case TypeCode.Double:
				Emit(OpCodes.Stelem_R8);
				break;
			case TypeCode.Object:
				if ((object)compiledType == typeof(object))
				{
					Emit(OpCodes.Stelem_Ref);
				}
				else
				{
					Emit(OpCodes.Stelem, compiledType);
				}
				break;
			default:
				Emit(OpCodes.Stelem, compiledType);
				break;
			}
		}
		else
		{
			MethodInfo method = arrayType.CompiledType.GetMethod("Set", BindingFlags.Instance | BindingFlags.Public);
			EmitCall(method);
		}
	}

	internal void EmitArrayLoopBegin(IDataType arrayType, out Label[] loopBeginLabels, out Label[] loopEndLabels, out LocalStackObject[] loopCounts)
	{
		int arrayRank = arrayType.GetArrayRank();
		loopBeginLabels = new Label[arrayRank];
		loopEndLabels = new Label[arrayRank];
		loopCounts = new LocalStackObject[arrayRank];
		for (int i = 0; i < arrayRank; i++)
		{
			ref Label reference = ref loopEndLabels[i];
			reference = DefineLabel();
			ref Label reference2 = ref loopBeginLabels[i];
			reference2 = DefineLabel();
			loopCounts[i] = new LocalStackObject(BuiltinDataType.Int32);
			Emit(OpCodes.Ldc_I4_0);
			loopCounts[i].StoreFromStack(this);
			Emit(OpCodes.Br, loopEndLabels[i]);
			MarkLabel(loopBeginLabels[i]);
		}
	}

	internal void EmitArrayLoopEnd(IDataType arrayType, IStackObject[] dimLengths, Label[] loopBeginLabels, Label[] loopEndLabels, LocalStackObject[] loopCounts)
	{
		EmitArrayLoopEnd(arrayType, dimLengths, loopBeginLabels, loopEndLabels, loopCounts, null);
	}

	internal void EmitArrayLoopEnd(IDataType arrayType, IStackObject[] dimLengths, Label[] loopBeginLabels, Label[] loopEndLabels, LocalStackObject[] loopCounts, Action<int> doAtTheEnd)
	{
		int arrayRank = arrayType.GetArrayRank();
		LogicException.Assert(dimLengths.Length == arrayRank);
		LogicException.Assert(loopBeginLabels.Length == arrayRank);
		LogicException.Assert(loopEndLabels.Length == arrayRank);
		LogicException.Assert(loopCounts.Length == arrayRank);
		for (int num = arrayRank - 1; num >= 0; num--)
		{
			loopCounts[num].LoadOnStack(this);
			Emit(OpCodes.Ldc_I4_1);
			Emit(OpCodes.Add);
			loopCounts[num].StoreFromStack(this);
			MarkLabel(loopEndLabels[num]);
			loopCounts[num].LoadOnStack(this);
			dimLengths[num].LoadOnStack(this);
			EmitTypedOp(OpCodes.Blt, loopBeginLabels[num], BuiltinDataType.Int32);
			doAtTheEnd?.Invoke(num);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal ConstructorInfo GetArrayConstructor(Type arrayType)
	{
		if (!arrayType.IsArray)
		{
			throw new ArgumentException("arrayType must be the type of an array.");
		}
		Type[] types = Enumerable.Repeat(typeof(int), arrayType.GetArrayRank()).ToArray();
		return arrayType.GetConstructor(types);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal MethodInfo GetInterfaceMethod(Type type, Type interfaceType, string methodName)
	{
		InterfaceMapping interfaceMap = type.GetInterfaceMap(interfaceType);
		for (int i = 0; i < interfaceMap.TargetMethods.Length; i++)
		{
			MethodInfo methodInfo = interfaceMap.TargetMethods[i];
			MethodInfo methodInfo2 = interfaceMap.InterfaceMethods[i];
			if (methodInfo2.Name == methodName)
			{
				if (methodInfo.IsPrivate)
				{
					return methodInfo2;
				}
				return methodInfo;
			}
		}
		throw new LogicException(methodName + " not found on " + type);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "EmitTypedOp", Justification = "TODO")]
	internal virtual void Emit(OpCode opcode)
	{
		if (opcode != opcode.GetUnsignedOpCodeIfNeeded(BuiltinDataType.UInt32))
		{
			throw new LogicException(opcode.Name + " should use EmitTypedOp because it is different for unsigned.");
		}
		_generator.Emit(opcode);
	}

	internal virtual void EmitTypedOp(OpCode opcode, IDataType operandType)
	{
		_generator.Emit(opcode.GetUnsignedOpCodeIfNeeded(operandType));
	}

	internal virtual void Emit(OpCode opcode, byte arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, sbyte arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, int arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, double arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, float arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, string arg)
	{
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, long arg)
	{
		_generator.Emit(opcode, arg);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "EmitTypedOp", Justification = "TODO")]
	internal virtual void Emit(OpCode opcode, Label arg)
	{
		if (opcode != opcode.GetUnsignedOpCodeIfNeeded(BuiltinDataType.UInt32))
		{
			throw new LogicException(opcode.Name + " should use EmitTypedOp because it is different for unsigned.");
		}
		_generator.Emit(opcode, arg);
	}

	internal virtual void EmitTypedOp(OpCode opcode, Label arg, IDataType operandType)
	{
		_generator.Emit(opcode.GetUnsignedOpCodeIfNeeded(operandType), arg);
	}

	internal virtual void EmitCall(MethodInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		OpCode opcode = ((arg.IsVirtual && (arg.DeclaringType.IsClass || arg.DeclaringType.IsInterface)) ? OpCodes.Callvirt : OpCodes.Call);
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, MethodInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		opcode.Verify(opcode != OpCodes.Call && opcode != OpCodes.Callvirt, ExceptionGenerator.Argument, "opcode");
		_generator.Emit(opcode, arg);
	}

	internal virtual void EmitCall(ConstructorInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		_generator.Emit(OpCodes.Call, arg);
	}

	internal virtual void Emit(OpCode opcode, ConstructorInfo arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		opcode.Verify(opcode != OpCodes.Call && opcode != OpCodes.Callvirt, ExceptionGenerator.Argument, "opcode");
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, LocalBuilder arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, Type arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		_generator.Emit(opcode, arg);
	}

	internal virtual void Emit(OpCode opcode, FieldBuilder arg)
	{
		arg.VerifyArgumentIsNotNull("arg");
		_generator.Emit(opcode, arg);
	}

	internal virtual void MarkLabel(Label arg)
	{
		_generator.MarkLabel(arg);
	}

	internal virtual void BeginExceptionBlock()
	{
		_generator.BeginExceptionBlock();
	}

	internal virtual void EndExceptionBlock()
	{
		_generator.EndExceptionBlock();
	}

	internal virtual void BeginFinallyBlock()
	{
		_generator.BeginFinallyBlock();
	}

	internal virtual void BeginCatchBlock(Type exceptionType)
	{
		_generator.BeginCatchBlock(exceptionType);
	}

	internal virtual void EmitWriteLine(string s)
	{
		_generator.EmitWriteLine(s);
	}

	internal void EmitMethodCall(IMethodInfo methodInfo, IStackObject returnValue, IEnumerable<IStackObject> terminals, bool loadDataContext)
	{
		methodInfo.VerifyArgumentIsNotNull("methodInfo");
		terminals.VerifyArgumentIsNotNull("terminals");
		EmitLoadParameters(methodInfo, terminals, loadDataContext);
		EmitCall((MethodInfo)methodInfo.CompiledMethod);
		if (returnValue != null && returnValue.GetStackType() != BuiltinDataType.Void)
		{
			if (returnValue is Terminal terminal)
			{
				LogicException.Assert(terminal.OutputWire != null);
			}
			ConvertStackValue(methodInfo.ReturnType, returnValue.GetStackType());
			returnValue.StoreFromStack(this);
		}
	}

	internal void EmitConstructorCall(IConstructorInfo constructorInfo, IStackObject returnValue, IEnumerable<IStackObject> terminals)
	{
		constructorInfo.VerifyArgumentIsNotNull("constructorInfo");
		terminals.VerifyArgumentIsNotNull("terminals");
		EmitLoadParameters(constructorInfo, terminals, loadDataContext: false);
		Emit(OpCodes.Newobj, (ConstructorInfo)constructorInfo.CompiledMethod);
		if (returnValue != null && returnValue.GetStackType() != BuiltinDataType.Void)
		{
			if (returnValue is Terminal terminal)
			{
				LogicException.Assert(terminal.OutputWire != null);
			}
			returnValue.StoreFromStack(this);
		}
	}

	private void EmitLoadParameters(IMethodBase methodInfo, IEnumerable<IStackObject> parameters, bool loadDataContext)
	{
		IEnumerable<IParameterInfo> parameters2 = methodInfo.GetParameters();
		IEnumerator<IStackObject> enumerator = parameters.GetEnumerator();
		IEnumerator<IParameterInfo> enumerator2 = parameters2.GetEnumerator();
		if (!methodInfo.IsStatic && !methodInfo.IsConstructor)
		{
			enumerator.MoveNext();
			if (enumerator.Current.GetStackType().IsValueType)
			{
				if (methodInfo.IsVirtual && !methodInfo.DeclaringType.IsValueType)
				{
					parameters.First().LoadOnStack(this);
					Emit(OpCodes.Box, parameters.First().GetStackType().CompiledType);
				}
				else if (enumerator.Current is Terminal terminal)
				{
					LoadByRefTerminal(terminal, parameters.First().GetStackType().MakeByRefDataType());
				}
				else
				{
					parameters.First().LoadReferenceOnStack(this);
				}
			}
			else
			{
				parameters.First().LoadOnStack(this);
				if (parameters.First() is Terminal { OutputWire: not null } terminal2)
				{
					terminal2.OutputWire.StoreFromStack(this);
					terminal2.OutputWire.LoadValueOrReference(this, isByReference: false);
				}
			}
		}
		if (loadDataContext)
		{
			LoadDataContextOntoStack();
			enumerator2.MoveNext();
		}
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			IParameterInfo current = enumerator2.Current;
			if (enumerator.Current is Terminal terminal3)
			{
				if (terminal3.Name == "$$RETURN$$")
				{
					throw new ArgumentException("Should not have return terminals in the list of parameter terminals.", "parameters");
				}
				bool flag = !current.ParameterType.IsValueType || current.ParameterType.IsByRef;
				if (terminal3.IsInputWired)
				{
					if (flag)
					{
						LoadByRefTerminal(terminal3, current.ParameterType);
						continue;
					}
					terminal3.InputWire.LoadOnStack(this);
					ConvertStackValue(terminal3.InputWire.InputTerminal.TerminalType, current.ParameterType);
					continue;
				}
				if (terminal3.Direction == TerminalDirection.Input && !current.ParameterType.IsByRef)
				{
					LoadParameterDefault(current, current.ParameterType);
					continue;
				}
				if (!current.IsOut)
				{
					LoadParameterDefault(current, terminal3.TerminalType);
					terminal3.OutputWire.StoreFromStack(this);
				}
				terminal3.OutputWire.LoadValueOrReference(this, current.ParameterType.IsByRef);
			}
			else if (current.ParameterType.IsByRef)
			{
				enumerator.Current.LoadReferenceOnStack(this);
			}
			else
			{
				enumerator.Current.LoadOnStack(this);
				ConvertStackValue(enumerator.Current.GetStackType(), current.ParameterType);
			}
		}
	}

	private void LoadParameterDefault(IParameterInfo parameterInfo, IDataType desiredType)
	{
		object defaultValue = parameterInfo.DefaultValue;
		if (defaultValue != null && defaultValue != DBNull.Value && defaultValue != Missing.Value)
		{
			LoadConstantOnTheStack(defaultValue, desiredType);
		}
		else
		{
			EmitLoadDefaultValue(desiredType);
		}
	}

	private void LoadByRefTerminal(Terminal terminal, IDataType parameterType)
	{
		IDataType dataType = (parameterType.IsByRef ? parameterType.GetElementType() : parameterType);
		terminal.InputWire.LoadOnStack(this);
		ConvertStackValue(terminal.InputWire.InputTerminal.TerminalType, dataType);
		if (terminal.OutputWire != null)
		{
			terminal.OutputWire.StoreFromStack(this);
			terminal.OutputWire.LoadValueOrReference(this, parameterType.IsByRef);
		}
		else if (parameterType.IsByRef)
		{
			LocalBuilder local = DeclareLocal(dataType.CompiledType);
			StoreLocal(local);
			LoadLocalByReference(local);
		}
	}

	internal void EnforceRangeIfFloatingPoint(IDataType inputType)
	{
		if (inputType == BuiltinDataType.Double)
		{
			Emit(OpCodes.Conv_R8);
		}
		else if (inputType == BuiltinDataType.Single)
		{
			Emit(OpCodes.Conv_R4);
		}
	}
}
