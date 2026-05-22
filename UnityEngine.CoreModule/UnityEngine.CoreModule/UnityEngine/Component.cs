using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000110 RID: 272
	[RequiredByNativeCode]
	[NativeClass("Unity::Component")]
	[NativeHeader("Runtime/Export/Scripting/Component.bindings.h")]
	public class Component : Object
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060005CD RID: 1485
		public extern Transform transform
		{
			[FreeFunction("GetTransform", HasExplicitThis = true, ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060005CE RID: 1486
		public extern GameObject gameObject
		{
			[FreeFunction("GetGameObject", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0000E944 File Offset: 0x0000CB44
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponent(Type type)
		{
			return this.gameObject.GetComponent(type);
		}

		// Token: 0x060005D0 RID: 1488
		[FreeFunction(HasExplicitThis = true, ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue);

		// Token: 0x060005D1 RID: 1489 RVA: 0x0000E964 File Offset: 0x0000CB64
		public unsafe T GetComponent<T>()
		{
			CastHelper<T> castHelper = default(CastHelper<T>);
			this.GetComponentFastPath(typeof(T), new IntPtr((void*)(&castHelper.onePointerFurtherThanT)));
			return castHelper.t;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0000E9A4 File Offset: 0x0000CBA4
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public bool TryGetComponent(Type type, out Component component)
		{
			return this.gameObject.TryGetComponent(type, out component);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0000E9C4 File Offset: 0x0000CBC4
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInChildren(Type t, bool includeInactive)
		{
			return this.gameObject.GetComponentInChildren(t, includeInactive);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		[ExcludeFromDocs]
		public T GetComponentInChildren<T>()
		{
			return (T)((object)this.GetComponentInChildren(typeof(T), false));
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		public void GetComponentsInChildren<T>(bool includeInactive, List<T> result)
		{
			this.gameObject.GetComponentsInChildren<T>(includeInactive, result);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0000EA1D File Offset: 0x0000CC1D
		public void GetComponentsInChildren<T>(List<T> results)
		{
			this.GetComponentsInChildren<T>(false, results);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		[TypeInferenceRule(TypeInferenceRules.TypeReferencedByFirstArgument)]
		public Component GetComponentInParent(Type t, bool includeInactive)
		{
			return this.gameObject.GetComponentInParent(t, includeInactive);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		public T GetComponentInParent<T>()
		{
			return (T)((object)this.GetComponentInParent(typeof(T), false));
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0000EA74 File Offset: 0x0000CC74
		public T[] GetComponentsInParent<T>(bool includeInactive)
		{
			return this.gameObject.GetComponentsInParent<T>(includeInactive);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000EA92 File Offset: 0x0000CC92
		public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
		{
			this.gameObject.GetComponentsInParent<T>(includeInactive, results);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		public T[] GetComponentsInParent<T>()
		{
			return this.GetComponentsInParent<T>(false);
		}

		// Token: 0x060005DC RID: 1500
		[FreeFunction(HasExplicitThis = true, ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetComponentsForListInternal(Type searchType, object resultList);

		// Token: 0x060005DD RID: 1501 RVA: 0x0000EABD File Offset: 0x0000CCBD
		public void GetComponents(Type type, List<Component> results)
		{
			this.GetComponentsForListInternal(type, results);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0000EAC9 File Offset: 0x0000CCC9
		public void GetComponents<T>(List<T> results)
		{
			this.GetComponentsForListInternal(typeof(T), results);
		}

		// Token: 0x17000117 RID: 279
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000EADE File Offset: 0x0000CCDE
		public string tag
		{
			set
			{
				this.gameObject.tag = value;
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		public T[] GetComponents<T>()
		{
			return this.gameObject.GetComponents<T>();
		}
	}
}
