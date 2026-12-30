// WarmUp.cs (Remilia): Compiles the code in advance to avoid stutter.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace RemiliaScarlet;

internal static class WarmUp
{
	private const double MillisecondsPerFrame = 3.0;

	private const BindingFlags Everything = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public static IEnumerator Compile()
	{
		Stopwatch clock = Stopwatch.StartNew();
		Stopwatch inThisFrame = Stopwatch.StartNew();
		double all = 0.0;
		int count = 0;
		foreach (MethodInfo item in Methods())
		{
			try
			{
				item.MethodHandle.GetFunctionPointer();
				count++;
			}
			catch (Exception)
			{
			}
			if (inThisFrame.Elapsed.TotalMilliseconds >= 3.0)
			{
				all += inThisFrame.Elapsed.TotalMilliseconds;
				yield return null;
				inThisFrame.Restart();
			}
		}
		ModBehaviour.Log("made ready " + count + " methods in " + all.ToString("F0") + " ms, spread over " + clock.Elapsed.TotalSeconds.ToString("F1") + " s");
	}

	private static IEnumerable<MethodInfo> Methods()
	{
		Type[] types;
		try
		{
			types = typeof(WarmUp).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if (type == null || type.ContainsGenericParameters)
			{
				continue;
			}
			MethodInfo[] methods;
			try
			{
				methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			}
			catch (Exception)
			{
				continue;
			}
			MethodInfo[] array2 = methods;
			foreach (MethodInfo methodInfo in array2)
			{
				if (!methodInfo.IsAbstract && !methodInfo.ContainsGenericParameters)
				{
					yield return methodInfo;
				}
			}
		}
	}
}
