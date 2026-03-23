using System;
using System.Collections.Generic;
using UnityEngine;

public static class CriDisposableObjectManager
{
	public enum ModuleType
	{
		Atom = 0,
		AtomMic = 1,
		Fs = 2,
		FsWeb = 3,
		Mana = 4,
		Lips = 5
	}

	public struct ObjectRef
	{
		public Guid guid;

		public ModuleType type;

		public WeakReference weakRef;

		public ObjectRef(Guid _guid, WeakReference _weakRef, ModuleType _type)
		{
			guid = _guid;
			type = _type;
			weakRef = _weakRef;
		}
	}

	private static List<ObjectRef> refList = new List<ObjectRef>();

	private static int SearchForDisposable(CriDisposable disposable)
	{
		lock (refList)
		{
			for (int num = refList.Count - 1; num >= 0; num--)
			{
				if (refList[num].guid == disposable.guid)
				{
					return num;
				}
			}
		}
		return -1;
	}

	public static void Register(CriDisposable disposable, ModuleType type)
	{
		if (SearchForDisposable(disposable) >= 0)
		{
			Debug.LogWarning("[CRIWARE] Internal: Duplicated object GUID");
			return;
		}
		WeakReference weakRef = new WeakReference(disposable, true);
		lock (refList)
		{
			refList.Add(new ObjectRef(disposable.guid, weakRef, type));
		}
	}

	public static bool Unregister(CriDisposable disposable)
	{
		lock (refList)
		{
			int num = SearchForDisposable(disposable);
			if (num >= 0)
			{
				refList.RemoveAt(num);
				return true;
			}
		}
		return false;
	}

	public static bool IsDisposed(CriDisposable disposable)
	{
		return SearchForDisposable(disposable) < 0;
	}

	public static void CallOnModuleFinalization(ModuleType type)
	{
		DisposeAll(type);
	}

	private static int GetNextWithType(ModuleType type)
	{
		for (int num = refList.Count - 1; num >= 0; num--)
		{
			if (refList[num].type == type)
			{
				return num;
			}
		}
		return -1;
	}

	public static void DisposeAll(ModuleType type)
	{
		lock (refList)
		{
			while (true)
			{
				int nextWithType = GetNextWithType(type);
				if (nextWithType < 0)
				{
					break;
				}
				CriDisposable criDisposable = (CriDisposable)refList[nextWithType].weakRef.Target;
				if (criDisposable != null)
				{
					criDisposable.Dispose();
					continue;
				}
				Debug.LogWarning("[CRIWARE] Internal: Object disposal(Type:" + refList[nextWithType].type.ToString() + ") not handled by CriDisposableObjectManager; memory leak may have occured.");
				refList.RemoveAt(nextWithType);
			}
		}
	}
}
