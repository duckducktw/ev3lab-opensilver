using System;
using System.Diagnostics;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using NationalInstruments;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;

[assembly: AssemblyDataTypeDescriptors(new Type[]
{
	typeof(DoubleDescriptor),
	typeof(SingleDescriptor),
	typeof(Int64Descriptor),
	typeof(Int32Descriptor),
	typeof(Int16Descriptor),
	typeof(SByteDescriptor),
	typeof(UInt64Descriptor),
	typeof(UInt32Descriptor),
	typeof(UInt16Descriptor),
	typeof(ByteDescriptor),
	typeof(StringDescriptor),
	typeof(ComplexDescriptor),
	typeof(TimeDescriptor),
	typeof(AnalogWaveformDescriptor<>),
	typeof(Array1DDescriptor<>),
	typeof(Array2DDescriptor<>),
	typeof(EnumerableDescriptor<, >),
	typeof(ObservableCollectionDescriptor<, >)
})]
[assembly: DebuggerDisplay("\\{Samples={Samples.Count} Signals={Signals.Count}}", Target = typeof(DigitalWaveform))]
[assembly: AssemblyCompany("National Instruments")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2012.  All Rights Reserved.")]
[assembly: DebuggerDisplay("\\{{Real} + {Imaginary}i}", Target = typeof(ComplexDouble))]
[assembly: AssemblyInformationalVersion("12.0.405.146")]
[assembly: AssemblyProduct("Measurement Studio 12.0 for Visual Studio 2010 Release")]
[assembly: DebuggerDisplay("\\{{Real} + {Imaginary}i}", Target = typeof(ComplexInt16))]
[assembly: AssemblyTrademark("Measurement Studio is a registered trademark of National Instruments.")]
[assembly: CLSCompliant(true)]
[assembly: InternalsVisibleTo("NationalInstruments.Tests.Common.xUnit")]
[assembly: ComVisible(false)]
[assembly: NeutralResourcesLanguage("en-US")]
[assembly: AssemblyConfiguration("Measurement Studio .NET Release Build")]
[assembly: AssemblyDefaultAlias("NationalInstruments.Common.dll")]
[assembly: AssemblyTitle("National Instruments Common")]
[assembly: AssemblyDescription("Common types for Measurement Studio .NET libraries.")]
[assembly: AssemblyVersion("12.0.405.146")]
