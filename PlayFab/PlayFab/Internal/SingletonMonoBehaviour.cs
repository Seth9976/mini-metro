using System;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000296 RID: 662
	public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00018694 File Offset: 0x00016894
		public static T instance
		{
			get
			{
				SingletonMonoBehaviour<T>.CreateInstance();
				return SingletonMonoBehaviour<T>._instance;
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000186A0 File Offset: 0x000168A0
		public static void CreateInstance()
		{
			if (SingletonMonoBehaviour<T>._instance == null)
			{
				SingletonMonoBehaviour<T>._instance = global::UnityEngine.Object.FindObjectOfType<T>();
				if (SingletonMonoBehaviour<T>._instance == null)
				{
					SingletonMonoBehaviour<T>._instance = new GameObject(typeof(T).Name).AddComponent<T>();
				}
				if (!SingletonMonoBehaviour<T>._instance.initialized)
				{
					SingletonMonoBehaviour<T>._instance.Initialize();
					SingletonMonoBehaviour<T>._instance.initialized = true;
				}
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00018729 File Offset: 0x00016929
		public virtual void Awake()
		{
			if (Application.isPlaying)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(this);
			}
			if (SingletonMonoBehaviour<T>._instance != null)
			{
				global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00002103 File Offset: 0x00000303
		protected virtual void Initialize()
		{
		}

		// Token: 0x04000DFC RID: 3580
		private static T _instance;

		// Token: 0x04000DFD RID: 3581
		protected bool initialized;
	}
}
