using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading;

namespace System.Reflection
{
	// Token: 0x02000631 RID: 1585
	[ComDefaultInterface(typeof(_Assembly))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(0)]
	internal class RuntimeAssembly : Assembly
	{
		// Token: 0x06002F9B RID: 12187 RVA: 0x000B479C File Offset: 0x000B299C
		protected RuntimeAssembly()
		{
			this.resolve_event_holder = new Assembly.ResolveEventHolder();
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000B47AF File Offset: 0x000B29AF
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			UnitySerializationHolder.GetUnitySerializationInfo(info, 6, this.FullName, this);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x00032BF0 File Offset: 0x00030DF0
		internal static RuntimeAssembly GetExecutingAssembly(ref StackCrawlMark stackMark)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000B47D0 File Offset: 0x000B29D0
		internal static AssemblyName CreateAssemblyName(string assemblyString, bool forIntrospection, out RuntimeAssembly assemblyFromResolveEvent)
		{
			if (assemblyString == null)
			{
				throw new ArgumentNullException("assemblyString");
			}
			if (assemblyString.Length == 0 || assemblyString[0] == '\0')
			{
				throw new ArgumentException(Environment.GetResourceString("String cannot have zero length."));
			}
			if (forIntrospection)
			{
				AppDomain.CheckReflectionOnlyLoadSupported();
			}
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = assemblyString;
			assemblyFromResolveEvent = null;
			return assemblyName;
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000B4823 File Offset: 0x000B2A23
		internal static RuntimeAssembly InternalLoadAssemblyName(AssemblyName assemblyRef, Evidence assemblySecurity, RuntimeAssembly reqAssembly, ref StackCrawlMark stackMark, bool throwOnFileNotFound, bool forIntrospection, bool suppressSecurityChecks)
		{
			if (assemblyRef == null)
			{
				throw new ArgumentNullException("assemblyRef");
			}
			if (assemblyRef.CodeBase != null)
			{
				AppDomain.CheckLoadFromSupported();
			}
			assemblyRef = (AssemblyName)assemblyRef.Clone();
			if (assemblySecurity != null)
			{
			}
			return (RuntimeAssembly)Assembly.Load(assemblyRef);
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000B485E File Offset: 0x000B2A5E
		internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return (RuntimeAssembly)Assembly.LoadWithPartialName(partialName, securityEvidence);
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000B486C File Offset: 0x000B2A6C
		internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return RuntimeAssembly.LoadWithPartialNameInternal(an.ToString(), securityEvidence, ref stackMark);
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x000B487B File Offset: 0x000B2A7B
		public override AssemblyName GetName(bool copiedName)
		{
			if (SecurityManager.SecurityEnabled)
			{
				string codeBase = this.CodeBase;
			}
			return AssemblyName.Create(this, true);
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000B4892 File Offset: 0x000B2A92
		public override Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			if (name == null)
			{
				throw new ArgumentNullException(name);
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("name", "Name cannot be empty");
			}
			return base.InternalGetType(null, name, throwOnError, ignoreCase);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000B48C0 File Offset: 0x000B2AC0
		public override Module GetModule(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("Name can't be empty");
			}
			foreach (Module module in this.GetModules(true))
			{
				if (module.ScopeName == name)
				{
					return module;
				}
			}
			return null;
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000B4919 File Offset: 0x000B2B19
		public override AssemblyName[] GetReferencedAssemblies()
		{
			return Assembly.GetReferencedAssemblies(this);
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x000B4924 File Offset: 0x000B2B24
		public override Module[] GetModules(bool getResourceModules)
		{
			Module[] modulesInternal = this.GetModulesInternal();
			if (!getResourceModules)
			{
				List<Module> list = new List<Module>(modulesInternal.Length);
				foreach (Module module in modulesInternal)
				{
					if (!module.IsResource())
					{
						list.Add(module);
					}
				}
				return list.ToArray();
			}
			return modulesInternal;
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x000B4972 File Offset: 0x000B2B72
		[MonoTODO("Always returns the same as GetModules")]
		public override Module[] GetLoadedModules(bool getResourceModules)
		{
			return this.GetModules(getResourceModules);
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x000B497C File Offset: 0x000B2B7C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override Assembly GetSatelliteAssembly(CultureInfo culture)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return base.GetSatelliteAssembly(culture, null, true, ref stackCrawlMark);
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x000B4998 File Offset: 0x000B2B98
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override Assembly GetSatelliteAssembly(CultureInfo culture, Version version)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return base.GetSatelliteAssembly(culture, version, true, ref stackCrawlMark);
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x000B49B2 File Offset: 0x000B2BB2
		[ComVisible(false)]
		public override Module ManifestModule
		{
			get
			{
				return this.GetManifestModule();
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000B49BA File Offset: 0x000B2BBA
		public override bool GlobalAssemblyCache
		{
			get
			{
				return this.get_global_assembly_cache();
			}
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x000B49C2 File Offset: 0x000B2BC2
		public override Type[] GetExportedTypes()
		{
			return this.GetTypes(true);
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000B49CC File Offset: 0x000B2BCC
		internal static byte[] GetAotId()
		{
			byte[] array = new byte[16];
			if (RuntimeAssembly.GetAotIdInternal(array))
			{
				return array;
			}
			return null;
		}

		// Token: 0x06002FAE RID: 12206
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string get_code_base(Assembly a, bool escaped);

		// Token: 0x06002FAF RID: 12207
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string get_location();

		// Token: 0x06002FB0 RID: 12208
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string get_fullname(Assembly a);

		// Token: 0x06002FB1 RID: 12209
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool GetAotIdInternal(byte[] aotid);

		// Token: 0x06002FB2 RID: 12210
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string InternalImageRuntimeVersion(Assembly a);

		// Token: 0x06002FB3 RID: 12211
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern bool get_global_assembly_cache();

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002FB4 RID: 12212
		public override extern MethodInfo EntryPoint
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002FB5 RID: 12213
		[ComVisible(false)]
		public override extern bool ReflectionOnly
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x000B49EC File Offset: 0x000B2BEC
		internal static string GetCodeBase(Assembly a, bool escaped)
		{
			string text = RuntimeAssembly.get_code_base(a, escaped);
			if (SecurityManager.SecurityEnabled && string.Compare("FILE://", 0, text, 0, 7, true, CultureInfo.InvariantCulture) == 0)
			{
				string text2 = text.Substring(7);
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, text2).Demand();
			}
			return text;
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x000B4A33 File Offset: 0x000B2C33
		public override string CodeBase
		{
			get
			{
				return RuntimeAssembly.GetCodeBase(this, false);
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x000B4A3C File Offset: 0x000B2C3C
		public override string EscapedCodeBase
		{
			get
			{
				return RuntimeAssembly.GetCodeBase(this, true);
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x000B4A45 File Offset: 0x000B2C45
		public override string FullName
		{
			get
			{
				return RuntimeAssembly.get_fullname(this);
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002FBA RID: 12218 RVA: 0x000B4A4D File Offset: 0x000B2C4D
		[ComVisible(false)]
		public override string ImageRuntimeVersion
		{
			get
			{
				return RuntimeAssembly.InternalImageRuntimeVersion(this);
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x000B4A55 File Offset: 0x000B2C55
		internal override IntPtr MonoAssembly
		{
			get
			{
				return this._mono_assembly;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x000B4A5D File Offset: 0x000B2C5D
		internal override bool FromByteArray
		{
			set
			{
				this.fromByteArray = value;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x000B4A68 File Offset: 0x000B2C68
		public override string Location
		{
			get
			{
				if (this.fromByteArray)
				{
					return string.Empty;
				}
				string location = this.get_location();
				if (location != string.Empty && SecurityManager.SecurityEnabled)
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, location).Demand();
				}
				return location;
			}
		}

		// Token: 0x06002FBE RID: 12222
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info);

		// Token: 0x06002FBF RID: 12223 RVA: 0x000B4AAC File Offset: 0x000B2CAC
		public override ManifestResourceInfo GetManifestResourceInfo(string resourceName)
		{
			if (resourceName == null)
			{
				throw new ArgumentNullException("resourceName");
			}
			if (resourceName.Length == 0)
			{
				throw new ArgumentException("String cannot have zero length.");
			}
			ManifestResourceInfo manifestResourceInfo = new ManifestResourceInfo(null, null, (ResourceLocation)0);
			if (this.GetManifestResourceInfoInternal(resourceName, manifestResourceInfo))
			{
				return manifestResourceInfo;
			}
			return null;
		}

		// Token: 0x06002FC0 RID: 12224
		[MethodImpl(MethodImplOptions.InternalCall)]
		public override extern string[] GetManifestResourceNames();

		// Token: 0x06002FC1 RID: 12225
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern IntPtr GetManifestResourceInternal(string name, out int size, out Module module);

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000B4AF0 File Offset: 0x000B2CF0
		public unsafe override Stream GetManifestResourceStream(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("String cannot have zero length.", "name");
			}
			ManifestResourceInfo manifestResourceInfo = this.GetManifestResourceInfo(name);
			if (manifestResourceInfo == null)
			{
				Assembly assembly = AppDomain.CurrentDomain.DoResourceResolve(name, this);
				if (assembly != null && assembly != this)
				{
					return assembly.GetManifestResourceStream(name);
				}
				return null;
			}
			else
			{
				if (manifestResourceInfo.ReferencedAssembly != null)
				{
					return manifestResourceInfo.ReferencedAssembly.GetManifestResourceStream(name);
				}
				if (manifestResourceInfo.FileName != null && manifestResourceInfo.ResourceLocation == (ResourceLocation)0)
				{
					if (this.fromByteArray)
					{
						throw new FileNotFoundException(manifestResourceInfo.FileName);
					}
					return new FileStream(Path.Combine(Path.GetDirectoryName(this.Location), manifestResourceInfo.FileName), FileMode.Open, FileAccess.Read);
				}
				else
				{
					int num;
					Module module;
					IntPtr manifestResourceInternal = this.GetManifestResourceInternal(name, out num, out module);
					if (manifestResourceInternal == (IntPtr)0)
					{
						return null;
					}
					return new RuntimeAssembly.UnmanagedMemoryStreamForModule((byte*)(void*)manifestResourceInternal, (long)num, module);
				}
			}
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x000B4BE4 File Offset: 0x000B2DE4
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override Stream GetManifestResourceStream(Type type, string name)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return base.GetManifestResourceStream(type, name, false, ref stackCrawlMark);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x0003B894 File Offset: 0x00039A94
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x000B30A9 File Offset: 0x000B12A9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x000B30B2 File Offset: 0x000B12B2
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x000B4BFE File Offset: 0x000B2DFE
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return CustomAttributeData.GetCustomAttributes(this);
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06002FC8 RID: 12232 RVA: 0x000B4C06 File Offset: 0x000B2E06
		// (remove) Token: 0x06002FC9 RID: 12233 RVA: 0x000B4C14 File Offset: 0x000B2E14
		public override event ModuleResolveEventHandler ModuleResolve
		{
			add
			{
				this.resolve_event_holder.ModuleResolve += value;
			}
			remove
			{
				this.resolve_event_holder.ModuleResolve -= value;
			}
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000B4C22 File Offset: 0x000B2E22
		internal override Module GetManifestModule()
		{
			return this.GetManifestModuleInternal();
		}

		// Token: 0x06002FCB RID: 12235
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Module GetManifestModuleInternal();

		// Token: 0x06002FCC RID: 12236
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal override extern Module[] GetModulesInternal();

		// Token: 0x06002FCD RID: 12237
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern object GetFilesInternal(string name, bool getResourceModules);

		// Token: 0x06002FCE RID: 12238 RVA: 0x000B4C2C File Offset: 0x000B2E2C
		public override FileStream[] GetFiles(bool getResourceModules)
		{
			string[] array = (string[])this.GetFilesInternal(null, getResourceModules);
			if (array == null)
			{
				return EmptyArray<FileStream>.Value;
			}
			string location = this.Location;
			FileStream[] array2;
			if (location != string.Empty)
			{
				array2 = new FileStream[array.Length + 1];
				array2[0] = new FileStream(location, FileMode.Open, FileAccess.Read);
				for (int i = 0; i < array.Length; i++)
				{
					array2[i + 1] = new FileStream(array[i], FileMode.Open, FileAccess.Read);
				}
			}
			else
			{
				array2 = new FileStream[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = new FileStream(array[j], FileMode.Open, FileAccess.Read);
				}
			}
			return array2;
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x000B4CC4 File Offset: 0x000B2EC4
		public override FileStream GetFile(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException(null, "Name cannot be null.");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("Empty name is not valid");
			}
			string text = (string)this.GetFilesInternal(name, true);
			if (text != null)
			{
				return new FileStream(text, FileMode.Open, FileAccess.Read);
			}
			return null;
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000B4D0E File Offset: 0x000B2F0E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000B4D16 File Offset: 0x000B2F16
		public override bool Equals(object o)
		{
			return this == o || (o != null && o is RuntimeAssembly && ((RuntimeAssembly)o)._mono_assembly == this._mono_assembly);
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000B4D43 File Offset: 0x000B2F43
		public override string ToString()
		{
			if (this.assemblyName != null)
			{
				return this.assemblyName;
			}
			this.assemblyName = this.FullName;
			return this.assemblyName;
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x000B4D66 File Offset: 0x000B2F66
		public override Evidence Evidence
		{
			get
			{
				return this.UnprotectedGetEvidence();
			}
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x000B4D70 File Offset: 0x000B2F70
		internal override Evidence UnprotectedGetEvidence()
		{
			if (this._evidence == null)
			{
				lock (this)
				{
					this._evidence = Evidence.GetDefaultHostEvidence(this);
				}
			}
			return this._evidence;
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000B4DC0 File Offset: 0x000B2FC0
		internal void Resolve()
		{
			lock (this)
			{
				this.LoadAssemblyPermissions();
				Evidence evidence = new Evidence(this.UnprotectedGetEvidence());
				evidence.AddHost(new PermissionRequestEvidence(this._minimum, this._optional, this._refuse));
				this._granted = SecurityManager.ResolvePolicy(evidence, this._minimum, this._optional, this._refuse, out this._denied);
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x000B4E48 File Offset: 0x000B3048
		internal override PermissionSet GrantedPermissionSet
		{
			get
			{
				if (this._granted == null)
				{
					if (SecurityManager.ResolvingPolicyLevel != null)
					{
						if (SecurityManager.ResolvingPolicyLevel.IsFullTrustAssembly(this))
						{
							return DefaultPolicies.FullTrust;
						}
						return null;
					}
					else
					{
						this.Resolve();
					}
				}
				return this._granted;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x000B4E7A File Offset: 0x000B307A
		internal override PermissionSet DeniedPermissionSet
		{
			get
			{
				if (this._granted == null)
				{
					if (SecurityManager.ResolvingPolicyLevel != null)
					{
						if (SecurityManager.ResolvingPolicyLevel.IsFullTrustAssembly(this))
						{
							return null;
						}
						return DefaultPolicies.FullTrust;
					}
					else
					{
						this.Resolve();
					}
				}
				return this._denied;
			}
		}

		// Token: 0x06002FD8 RID: 12248
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool LoadPermissions(Assembly a, ref IntPtr minimum, ref int minLength, ref IntPtr optional, ref int optLength, ref IntPtr refused, ref int refLength);

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000B4EAC File Offset: 0x000B30AC
		private void LoadAssemblyPermissions()
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			IntPtr zero3 = IntPtr.Zero;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (RuntimeAssembly.LoadPermissions(this, ref zero, ref num, ref zero2, ref num2, ref zero3, ref num3))
			{
				if (num > 0)
				{
					byte[] array = new byte[num];
					Marshal.Copy(zero, array, 0, num);
					this._minimum = SecurityManager.Decode(array);
				}
				if (num2 > 0)
				{
					byte[] array2 = new byte[num2];
					Marshal.Copy(zero2, array2, 0, num2);
					this._optional = SecurityManager.Decode(array2);
				}
				if (num3 > 0)
				{
					byte[] array3 = new byte[num3];
					Marshal.Copy(zero3, array3, 0, num3);
					this._refuse = SecurityManager.Decode(array3);
				}
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x000B4F56 File Offset: 0x000B3156
		public override PermissionSet PermissionSet
		{
			get
			{
				return this.GrantedPermissionSet;
			}
		}

		// Token: 0x0400191F RID: 6431
		internal IntPtr _mono_assembly;

		// Token: 0x04001920 RID: 6432
		internal Evidence _evidence;

		// Token: 0x04001921 RID: 6433
		internal Assembly.ResolveEventHolder resolve_event_holder;

		// Token: 0x04001922 RID: 6434
		internal PermissionSet _minimum;

		// Token: 0x04001923 RID: 6435
		internal PermissionSet _optional;

		// Token: 0x04001924 RID: 6436
		internal PermissionSet _refuse;

		// Token: 0x04001925 RID: 6437
		internal PermissionSet _granted;

		// Token: 0x04001926 RID: 6438
		internal PermissionSet _denied;

		// Token: 0x04001927 RID: 6439
		internal bool fromByteArray;

		// Token: 0x04001928 RID: 6440
		internal string assemblyName;

		// Token: 0x02000632 RID: 1586
		internal class UnmanagedMemoryStreamForModule : UnmanagedMemoryStream
		{
			// Token: 0x06002FDB RID: 12251 RVA: 0x000B4F5E File Offset: 0x000B315E
			public unsafe UnmanagedMemoryStreamForModule(byte* pointer, long length, Module module)
				: base(pointer, length)
			{
				this.module = module;
			}

			// Token: 0x06002FDC RID: 12252 RVA: 0x000B4F6F File Offset: 0x000B316F
			protected override void Dispose(bool disposing)
			{
				if (this._isOpen)
				{
					this.module = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x04001929 RID: 6441
			private Module module;
		}
	}
}
