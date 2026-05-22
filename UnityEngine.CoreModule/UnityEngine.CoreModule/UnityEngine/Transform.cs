using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000156 RID: 342
	[NativeHeader("Configuration/UnityConfigure.h")]
	[NativeHeader("Runtime/Transform/Transform.h")]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
	public class Transform : Component, IEnumerable
	{
		// Token: 0x06000733 RID: 1843 RVA: 0x000115A2 File Offset: 0x0000F7A2
		protected Transform()
		{
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000115AC File Offset: 0x0000F7AC
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x000115C2 File Offset: 0x0000F7C2
		public Vector3 position
		{
			get
			{
				Vector3 vector;
				this.get_position_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_position_Injected(ref value);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000115CC File Offset: 0x0000F7CC
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x000115E2 File Offset: 0x0000F7E2
		public Vector3 localPosition
		{
			get
			{
				Vector3 vector;
				this.get_localPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_localPosition_Injected(ref value);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x000115EC File Offset: 0x0000F7EC
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x0001160C File Offset: 0x0000F80C
		public Vector3 eulerAngles
		{
			get
			{
				return this.rotation.eulerAngles;
			}
			set
			{
				this.rotation = Quaternion.Euler(value);
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0001161C File Offset: 0x0000F81C
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x0001163C File Offset: 0x0000F83C
		public Vector3 localEulerAngles
		{
			get
			{
				return this.localRotation.eulerAngles;
			}
			set
			{
				this.localRotation = Quaternion.Euler(value);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0001164C File Offset: 0x0000F84C
		public Vector3 forward
		{
			get
			{
				return this.rotation * Vector3.forward;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00011670 File Offset: 0x0000F870
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x00011686 File Offset: 0x0000F886
		public Quaternion rotation
		{
			get
			{
				Quaternion quaternion;
				this.get_rotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_rotation_Injected(ref value);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00011690 File Offset: 0x0000F890
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000116A6 File Offset: 0x0000F8A6
		public Quaternion localRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_localRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_localRotation_Injected(ref value);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000116B0 File Offset: 0x0000F8B0
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x000116C6 File Offset: 0x0000F8C6
		public Vector3 localScale
		{
			get
			{
				Vector3 vector;
				this.get_localScale_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_localScale_Injected(ref value);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000116D0 File Offset: 0x0000F8D0
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000116E8 File Offset: 0x0000F8E8
		public Transform parent
		{
			get
			{
				return this.parentInternal;
			}
			set
			{
				bool flag = this is RectTransform;
				if (flag)
				{
					Debug.LogWarning("Parent of RectTransform is being set with parent property. Consider using the SetParent method instead, with the worldPositionStays argument set to false. This will retain local orientation and scale rather than world orientation and scale, which can prevent common UI scaling issues.", this);
				}
				this.parentInternal = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00011718 File Offset: 0x0000F918
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00011730 File Offset: 0x0000F930
		internal Transform parentInternal
		{
			get
			{
				return this.GetParent();
			}
			set
			{
				this.SetParent(value);
			}
		}

		// Token: 0x06000747 RID: 1863
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Transform GetParent();

		// Token: 0x06000748 RID: 1864 RVA: 0x0001173B File Offset: 0x0000F93B
		public void SetParent(Transform p)
		{
			this.SetParent(p, true);
		}

		// Token: 0x06000749 RID: 1865
		[FreeFunction("SetParent", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetParent(Transform parent, bool worldPositionStays);

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00011748 File Offset: 0x0000F948
		public Matrix4x4 worldToLocalMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_worldToLocalMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00011760 File Offset: 0x0000F960
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_localToWorldMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00011778 File Offset: 0x0000F978
		public void LookAt(Transform target, [DefaultValue("Vector3.up")] Vector3 worldUp)
		{
			bool flag = target;
			if (flag)
			{
				this.LookAt(target.position, worldUp);
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001179E File Offset: 0x0000F99E
		public void LookAt(Vector3 worldPosition, [DefaultValue("Vector3.up")] Vector3 worldUp)
		{
			this.Internal_LookAt(worldPosition, worldUp);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000117AA File Offset: 0x0000F9AA
		[FreeFunction("Internal_LookAt", HasExplicitThis = true)]
		private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
			this.Internal_LookAt_Injected(ref worldPosition, ref worldUp);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000117B8 File Offset: 0x0000F9B8
		public Vector3 TransformPoint(Vector3 position)
		{
			Vector3 vector;
			this.TransformPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000117D0 File Offset: 0x0000F9D0
		public Vector3 InverseTransformPoint(Vector3 position)
		{
			Vector3 vector;
			this.InverseTransformPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000751 RID: 1873
		public extern int childCount
		{
			[NativeMethod("GetChildrenCount")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000752 RID: 1874
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetAsFirstSibling();

		// Token: 0x06000753 RID: 1875
		[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern bool IsChildOf([NotNull("ArgumentNullException")] Transform parent);

		// Token: 0x06000754 RID: 1876 RVA: 0x000117E8 File Offset: 0x0000F9E8
		public IEnumerator GetEnumerator()
		{
			return new Transform.Enumerator(this);
		}

		// Token: 0x06000755 RID: 1877
		[NativeThrows]
		[FreeFunction("GetChild", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Transform GetChild(int index);

		// Token: 0x06000756 RID: 1878
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_position_Injected(out Vector3 ret);

		// Token: 0x06000757 RID: 1879
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_position_Injected(ref Vector3 value);

		// Token: 0x06000758 RID: 1880
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localPosition_Injected(out Vector3 ret);

		// Token: 0x06000759 RID: 1881
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localPosition_Injected(ref Vector3 value);

		// Token: 0x0600075A RID: 1882
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_rotation_Injected(out Quaternion ret);

		// Token: 0x0600075B RID: 1883
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_rotation_Injected(ref Quaternion value);

		// Token: 0x0600075C RID: 1884
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localRotation_Injected(out Quaternion ret);

		// Token: 0x0600075D RID: 1885
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localRotation_Injected(ref Quaternion value);

		// Token: 0x0600075E RID: 1886
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localScale_Injected(out Vector3 ret);

		// Token: 0x0600075F RID: 1887
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_localScale_Injected(ref Vector3 value);

		// Token: 0x06000760 RID: 1888
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_worldToLocalMatrix_Injected(out Matrix4x4 ret);

		// Token: 0x06000761 RID: 1889
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_localToWorldMatrix_Injected(out Matrix4x4 ret);

		// Token: 0x06000762 RID: 1890
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp);

		// Token: 0x06000763 RID: 1891
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TransformPoint_Injected(ref Vector3 position, out Vector3 ret);

		// Token: 0x06000764 RID: 1892
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret);

		// Token: 0x02000157 RID: 343
		private class Enumerator : IEnumerator
		{
			// Token: 0x06000765 RID: 1893 RVA: 0x00011800 File Offset: 0x0000FA00
			internal Enumerator(Transform outer)
			{
				this.outer = outer;
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000766 RID: 1894 RVA: 0x00011818 File Offset: 0x0000FA18
			public object Current
			{
				get
				{
					return this.outer.GetChild(this.currentIndex);
				}
			}

			// Token: 0x06000767 RID: 1895 RVA: 0x0001183C File Offset: 0x0000FA3C
			public bool MoveNext()
			{
				int childCount = this.outer.childCount;
				int num = this.currentIndex + 1;
				this.currentIndex = num;
				return num < childCount;
			}

			// Token: 0x06000768 RID: 1896 RVA: 0x0001186E File Offset: 0x0000FA6E
			public void Reset()
			{
				this.currentIndex = -1;
			}

			// Token: 0x04000544 RID: 1348
			private Transform outer;

			// Token: 0x04000545 RID: 1349
			private int currentIndex = -1;
		}
	}
}
