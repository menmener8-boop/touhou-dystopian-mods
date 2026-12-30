// ReferenceReader.cs (Remilia): Helper for the check-up: finds game members that are gone.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace RemiliaScarlet;

public static class ReferenceReader
{
	public class Missing
	{
		public Type InType;

		public MethodBase InMethod;

		public string What;

		public override string ToString()
		{
			return InType.Name + ((InMethod != null) ? ("." + InMethod.Name) : "") + " needs " + What;
		}
	}

	private const BindingFlags Declared = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly Dictionary<short, OpCode> opcodes = ReadOpcodes();

	public static List<Missing> FindMissing(Assembly assembly)
	{
		List<Missing> list = new List<Missing>();
		foreach (Type item in TypesOf(assembly, list))
		{
			CheckFields(item, list);
			foreach (MethodBase item2 in MethodsOf(item))
			{
				CheckBody(item, item2, list);
			}
		}
		return list;
	}

	private static IEnumerable<Type> TypesOf(Assembly assembly, List<Missing> missing)
	{
		try
		{
			return assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			Exception[] loaderExceptions = ex.LoaderExceptions;
			foreach (Exception ex2 in loaderExceptions)
			{
				if (ex2 != null)
				{
					missing.Add(new Missing
					{
						InType = typeof(ReferenceReader),
						What = ex2.Message
					});
				}
			}
			return Array.FindAll(ex.Types, (Type t) => t != null);
		}
	}

	private static IEnumerable<MethodBase> MethodsOf(Type type)
	{
		List<MethodBase> list = new List<MethodBase>();
		try
		{
			list.AddRange(type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			list.AddRange(type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static void CheckFields(Type type, List<Missing> missing)
	{
		try
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				GC.KeepAlive(fields[i].FieldType);
			}
		}
		catch (Exception e)
		{
			missing.Add(new Missing
			{
				InType = type,
				What = Describe(e)
			});
		}
	}

	private static void CheckBody(Type type, MethodBase method, List<Missing> missing)
	{
		Type[] methodArguments;
		MethodBody methodBody;
		try
		{
			GC.KeepAlive(method.GetParameters());
			GC.KeepAlive((method as MethodInfo)?.ReturnType);
			methodArguments = (method.IsGenericMethod ? method.GetGenericArguments() : null);
			methodBody = method.GetMethodBody();
		}
		catch (Exception e)
		{
			missing.Add(new Missing
			{
				InType = type,
				InMethod = method,
				What = Describe(e)
			});
			return;
		}
		if (methodBody == null)
		{
			return;
		}
		byte[] iLAsByteArray = methodBody.GetILAsByteArray();
		Type[] typeArguments = (type.IsGenericType ? type.GetGenericArguments() : null);
		HashSet<int> hashSet = new HashSet<int>();
		OpCode opCode;
		for (int i = 0; i < iLAsByteArray.Length; i += SizeOf(opCode.OperandType, iLAsByteArray, i))
		{
			short num = iLAsByteArray[i++];
			if (num == 254)
			{
				num = (short)(0xFE00 | iLAsByteArray[i++]);
			}
			opCode = opcodes[num];
			if (!NamesSomething(opCode.OperandType))
			{
				continue;
			}
			int num2 = BitConverter.ToInt32(iLAsByteArray, i);
			if (hashSet.Add(num2))
			{
				string text = Resolve(method.Module, num2, typeArguments, methodArguments);
				if (text != null)
				{
					missing.Add(new Missing
					{
						InType = type,
						InMethod = method,
						What = text
					});
				}
			}
		}
	}

	private static bool NamesSomething(OperandType kind)
	{
		if (kind != OperandType.InlineMethod && kind != OperandType.InlineField && kind != OperandType.InlineType)
		{
			return kind == OperandType.InlineTok;
		}
		return true;
	}

	private static string Resolve(Module module, int token, Type[] typeArguments, Type[] methodArguments)
	{
		try
		{
			return (module.ResolveMember(token, typeArguments, methodArguments) == null) ? "an unknown member" : null;
		}
		catch (Exception e)
		{
			return Describe(e);
		}
	}

	private static string Describe(Exception e)
	{
		return (e.InnerException ?? e).Message.Trim();
	}

	private static int SizeOf(OperandType kind, byte[] code, int at)
	{
		switch (kind)
		{
		case OperandType.InlineNone:
			return 0;
		case OperandType.ShortInlineBrTarget:
		case OperandType.ShortInlineI:
		case OperandType.ShortInlineVar:
			return 1;
		case OperandType.InlineVar:
			return 2;
		case OperandType.InlineI8:
		case OperandType.InlineR:
			return 8;
		case OperandType.InlineSwitch:
			return 4 + 4 * BitConverter.ToInt32(code, at);
		default:
			return 4;
		}
	}

	private static Dictionary<short, OpCode> ReadOpcodes()
	{
		Dictionary<short, OpCode> dictionary = new Dictionary<short, OpCode>();
		FieldInfo[] fields = typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i].GetValue(null) is OpCode value)
			{
				dictionary[value.Value] = value;
			}
		}
		return dictionary;
	}
}
