using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Hosting;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Policy;
using Mono.Security;
using Unity;

namespace System
{
	/// <summary>Represents assembly binding information that can be added to an instance of <see cref="T:System.AppDomain" />.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001B0 RID: 432
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(0)]
	public sealed class AppDomainSetup : IAppDomainSetup
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainSetup" /> class.</summary>
		// Token: 0x060010BA RID: 4282 RVA: 0x00003C4D File Offset: 0x00001E4D
		public AppDomainSetup()
		{
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000456A8 File Offset: 0x000438A8
		internal AppDomainSetup(AppDomainSetup setup)
		{
			this.application_base = setup.application_base;
			this.application_name = setup.application_name;
			this.cache_path = setup.cache_path;
			this.configuration_file = setup.configuration_file;
			this.dynamic_base = setup.dynamic_base;
			this.license_file = setup.license_file;
			this.private_bin_path = setup.private_bin_path;
			this.private_bin_path_probe = setup.private_bin_path_probe;
			this.shadow_copy_directories = setup.shadow_copy_directories;
			this.shadow_copy_files = setup.shadow_copy_files;
			this.publisher_policy = setup.publisher_policy;
			this.path_changed = setup.path_changed;
			this.loader_optimization = setup.loader_optimization;
			this.disallow_binding_redirects = setup.disallow_binding_redirects;
			this.disallow_code_downloads = setup.disallow_code_downloads;
			this._activationArguments = setup._activationArguments;
			this.domain_initializer = setup.domain_initializer;
			this.application_trust = setup.application_trust;
			this.domain_initializer_args = setup.domain_initializer_args;
			this.disallow_appbase_probe = setup.disallow_appbase_probe;
			this.configuration_bytes = setup.configuration_bytes;
			this.manager_assembly = setup.manager_assembly;
			this.manager_type = setup.manager_type;
			this.partial_visible_assemblies = setup.partial_visible_assemblies;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainSetup" /> class with the specified activation arguments required for manifest-based activation of an application domain.</summary>
		/// <param name="activationArguments">An object that specifies information required for the manifest-based activation of a new application domain.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="activationArguments" /> is null.</exception>
		// Token: 0x060010BC RID: 4284 RVA: 0x000457DB File Offset: 0x000439DB
		public AppDomainSetup(ActivationArguments activationArguments)
		{
			this._activationArguments = activationArguments;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainSetup" /> class with the specified activation context to use for manifest-based activation of an application domain.</summary>
		/// <param name="activationContext">The activation context to be used for an application domain.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="activationContext" /> is null.</exception>
		// Token: 0x060010BD RID: 4285 RVA: 0x000457EA File Offset: 0x000439EA
		public AppDomainSetup(ActivationContext activationContext)
		{
			this._activationArguments = new ActivationArguments(activationContext);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x00045800 File Offset: 0x00043A00
		private static string GetAppBase(string appBase)
		{
			if (appBase == null)
			{
				return null;
			}
			if (appBase == "")
			{
				appBase = Path.DirectorySeparatorChar.ToString();
			}
			if (appBase.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
			{
				appBase = new Uri(appBase).LocalPath;
				if (Path.DirectorySeparatorChar != '/')
				{
					appBase = appBase.Replace('/', Path.DirectorySeparatorChar);
				}
			}
			appBase = Path.GetFullPath(appBase);
			if (Path.DirectorySeparatorChar != '/')
			{
				bool flag = appBase.StartsWith("\\\\?\\", StringComparison.Ordinal);
				if (appBase.IndexOf(':', flag ? 6 : 2) != -1)
				{
					throw new NotSupportedException("The given path's format is not supported.");
				}
			}
			string directoryName = Path.GetDirectoryName(appBase);
			if (directoryName != null && directoryName.LastIndexOfAny(Path.GetInvalidPathChars()) >= 0)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid path characters in path: '{0}'"), appBase), "appBase");
			}
			string fileName = Path.GetFileName(appBase);
			if (fileName != null && fileName.LastIndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid filename characters in path: '{0}'"), appBase), "appBase");
			}
			return appBase;
		}

		/// <summary>Gets or sets the name of the directory containing the application.</summary>
		/// <returns>The name of the application base directory.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x00045900 File Offset: 0x00043B00
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0004590D File Offset: 0x00043B0D
		public string ApplicationBase
		{
			get
			{
				return AppDomainSetup.GetAppBase(this.application_base);
			}
			set
			{
				this.application_base = value;
			}
		}

		/// <summary>Gets or sets the name of the application.</summary>
		/// <returns>The name of the application.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00045916 File Offset: 0x00043B16
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0004591E File Offset: 0x00043B1E
		public string ApplicationName
		{
			get
			{
				return this.application_name;
			}
			set
			{
				this.application_name = value;
			}
		}

		/// <summary>Gets or sets the name of an area specific to the application where files are shadow copied. </summary>
		/// <returns>The fully qualified name of the directory path and file name where files are shadow copied.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00045927 File Offset: 0x00043B27
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0004592F File Offset: 0x00043B2F
		public string CachePath
		{
			get
			{
				return this.cache_path;
			}
			set
			{
				this.cache_path = value;
			}
		}

		/// <summary>Gets or sets the name of the configuration file for an application domain.</summary>
		/// <returns>The name of the configuration file.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x00045938 File Offset: 0x00043B38
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x00045987 File Offset: 0x00043B87
		public string ConfigurationFile
		{
			get
			{
				if (this.configuration_file == null)
				{
					return null;
				}
				if (Path.IsPathRooted(this.configuration_file))
				{
					return this.configuration_file;
				}
				if (this.ApplicationBase == null)
				{
					throw new MemberAccessException("The ApplicationBase must be set before retrieving this property.");
				}
				return Path.Combine(this.ApplicationBase, this.configuration_file);
			}
			set
			{
				this.configuration_file = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the &lt;publisherPolicy&gt; section of the configuration file is applied to an application domain.</summary>
		/// <returns>true if the &lt;publisherPolicy&gt; section of the configuration file for an application domain is ignored; false if the declared publisher policy is honored.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00045990 File Offset: 0x00043B90
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x00045998 File Offset: 0x00043B98
		public bool DisallowPublisherPolicy
		{
			get
			{
				return this.publisher_policy;
			}
			set
			{
				this.publisher_policy = value;
			}
		}

		/// <summary>Gets or sets the base directory where the directory for dynamically generated files is located.</summary>
		/// <returns>The directory where the <see cref="P:System.AppDomain.DynamicDirectory" /> is located.NoteThe return value of this property is different from the value assigned. See the Remarks section.</returns>
		/// <exception cref="T:System.MemberAccessException">This property cannot be set because the application name on the application domain is null.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x000459A4 File Offset: 0x00043BA4
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x000459F4 File Offset: 0x00043BF4
		public string DynamicBase
		{
			get
			{
				if (this.dynamic_base == null)
				{
					return null;
				}
				if (Path.IsPathRooted(this.dynamic_base))
				{
					return this.dynamic_base;
				}
				if (this.ApplicationBase == null)
				{
					throw new MemberAccessException("The ApplicationBase must be set before retrieving this property.");
				}
				return Path.Combine(this.ApplicationBase, this.dynamic_base);
			}
			set
			{
				if (this.application_name == null)
				{
					throw new MemberAccessException("ApplicationName must be set before the DynamicBase can be set.");
				}
				this.dynamic_base = Path.Combine(value, ((uint)this.application_name.GetHashCode()).ToString("x"));
			}
		}

		/// <summary>Gets or sets the location of the license file associated with this domain.</summary>
		/// <returns>The location and name of the license file.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00045A38 File Offset: 0x00043C38
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x00045A40 File Offset: 0x00043C40
		public string LicenseFile
		{
			get
			{
				return this.license_file;
			}
			set
			{
				this.license_file = value;
			}
		}

		/// <summary>Specifies the optimization policy used to load an executable.</summary>
		/// <returns>An enumerated constant that is used with the <see cref="T:System.LoaderOptimizationAttribute" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x00045A49 File Offset: 0x00043C49
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x00045A51 File Offset: 0x00043C51
		[MonoLimitation("In Mono this is controlled by the --share-code flag")]
		public LoaderOptimization LoaderOptimization
		{
			get
			{
				return this.loader_optimization;
			}
			set
			{
				this.loader_optimization = value;
			}
		}

		/// <summary>Gets or sets the display name of the assembly that provides the type of the application domain manager for application domains created using this <see cref="T:System.AppDomainSetup" /> object.</summary>
		/// <returns>The display name of the assembly that provides the <see cref="T:System.Type" /> of the application domain manager.</returns>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00045A5A File Offset: 0x00043C5A
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x00045A62 File Offset: 0x00043C62
		public string AppDomainManagerAssembly
		{
			get
			{
				return this.manager_assembly;
			}
			set
			{
				this.manager_assembly = value;
			}
		}

		/// <summary>Gets or sets the full name of the type that provides the application domain manager for application domains created using this <see cref="T:System.AppDomainSetup" /> object.</summary>
		/// <returns>The full name of the type, including the namespace.</returns>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00045A6B File Offset: 0x00043C6B
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x00045A73 File Offset: 0x00043C73
		public string AppDomainManagerType
		{
			get
			{
				return this.manager_type;
			}
			set
			{
				this.manager_type = value;
			}
		}

		/// <summary>Gets or sets a list of assemblies marked with the <see cref="F:System.Security.PartialTrustVisibilityLevel.NotVisibleByDefault" /> flag that are made visible to partial-trust code running in a sandboxed application domain. </summary>
		/// <returns>An array of partial assembly names, where each partial name consists of the simple assembly name and the public key.</returns>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00045A7C File Offset: 0x00043C7C
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00045A84 File Offset: 0x00043C84
		public string[] PartialTrustVisibleAssemblies
		{
			get
			{
				return this.partial_visible_assemblies;
			}
			set
			{
				if (value != null)
				{
					this.partial_visible_assemblies = (string[])value.Clone();
					Array.Sort<string>(this.partial_visible_assemblies, StringComparer.OrdinalIgnoreCase);
					return;
				}
				this.partial_visible_assemblies = null;
			}
		}

		/// <summary>Gets or sets the list of directories under the application base directory that are probed for private assemblies.</summary>
		/// <returns>A list of directory names separated by semicolons.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00045AB2 File Offset: 0x00043CB2
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x00045ABA File Offset: 0x00043CBA
		public string PrivateBinPath
		{
			get
			{
				return this.private_bin_path;
			}
			set
			{
				this.private_bin_path = value;
				this.path_changed = true;
			}
		}

		/// <summary>Gets or sets a string value that includes or excludes <see cref="P:System.AppDomainSetup.ApplicationBase" /> from the search path for the application, and searches only <see cref="P:System.AppDomainSetup.PrivateBinPath" />.</summary>
		/// <returns>A null reference (Nothing in Visual Basic) to include the application base path when searching for assemblies; any non-null string value to exclude the path. The default value is null.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x00045ACA File Offset: 0x00043CCA
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x00045AD2 File Offset: 0x00043CD2
		public string PrivateBinPathProbe
		{
			get
			{
				return this.private_bin_path_probe;
			}
			set
			{
				this.private_bin_path_probe = value;
				this.path_changed = true;
			}
		}

		/// <summary>Gets or sets the names of the directories containing assemblies to be shadow copied.</summary>
		/// <returns>A list of directory names separated by semicolons.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x00045AE2 File Offset: 0x00043CE2
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x00045AEA File Offset: 0x00043CEA
		public string ShadowCopyDirectories
		{
			get
			{
				return this.shadow_copy_directories;
			}
			set
			{
				this.shadow_copy_directories = value;
			}
		}

		/// <summary>Gets or sets a string that indicates whether shadow copying is turned on or off.</summary>
		/// <returns>The string value "true" to indicate that shadow copying is turned on; or "false" to indicate that shadow copying is turned off.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x00045AF3 File Offset: 0x00043CF3
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x00045AFB File Offset: 0x00043CFB
		public string ShadowCopyFiles
		{
			get
			{
				return this.shadow_copy_files;
			}
			set
			{
				this.shadow_copy_files = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether an application domain allows assembly binding redirection.</summary>
		/// <returns>true if redirection of assemblies is not allowed; false if it is allowed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00045B04 File Offset: 0x00043D04
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x00045B0C File Offset: 0x00043D0C
		public bool DisallowBindingRedirects
		{
			get
			{
				return this.disallow_binding_redirects;
			}
			set
			{
				this.disallow_binding_redirects = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether HTTP download of assemblies is allowed for an application domain.</summary>
		/// <returns>true if HTTP download of assemblies is not allowed; false if it is allowed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x00045B15 File Offset: 0x00043D15
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x00045B1D File Offset: 0x00043D1D
		public bool DisallowCodeDownload
		{
			get
			{
				return this.disallow_code_downloads;
			}
			set
			{
				this.disallow_code_downloads = value;
			}
		}

		/// <summary>Gets or sets a string that specifies the target version and profile of the .NET Framework for the application domain, in a format that can be parsed by the <see cref="M:System.Runtime.Versioning.FrameworkName.#ctor(System.String)" /> constructor. </summary>
		/// <returns>The target version and profile of the .NET Framework. </returns>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x00045B26 File Offset: 0x00043D26
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x00045B2E File Offset: 0x00043D2E
		public string TargetFrameworkName { get; set; }

		/// <summary>Gets or sets data about the activation of an application domain.</summary>
		/// <returns>An object that contains data about the activation of an application domain.</returns>
		/// <exception cref="T:System.InvalidOperationException">The property is set to an <see cref="T:System.Runtime.Hosting.ActivationArguments" /> object whose application identity does not match the application identity of the <see cref="T:System.Security.Policy.ApplicationTrust" /> object returned by the <see cref="P:System.AppDomainSetup.ApplicationTrust" /> property. No exception is thrown if the <see cref="P:System.AppDomainSetup.ApplicationTrust" /> property is null.</exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00045B37 File Offset: 0x00043D37
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x00045B54 File Offset: 0x00043D54
		public ActivationArguments ActivationArguments
		{
			get
			{
				if (this._activationArguments != null)
				{
					return this._activationArguments;
				}
				this.DeserializeNonPrimitives();
				return this._activationArguments;
			}
			set
			{
				this._activationArguments = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.AppDomainInitializer" /> delegate, which represents a callback method that is invoked when the application domain is initialized.</summary>
		/// <returns>A delegate that represents a callback method that is invoked when the application domain is initialized.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00045B5D File Offset: 0x00043D5D
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x00045B7A File Offset: 0x00043D7A
		[MonoLimitation("it needs to be invoked within the created domain")]
		public AppDomainInitializer AppDomainInitializer
		{
			get
			{
				if (this.domain_initializer != null)
				{
					return this.domain_initializer;
				}
				this.DeserializeNonPrimitives();
				return this.domain_initializer;
			}
			set
			{
				this.domain_initializer = value;
			}
		}

		/// <summary>Gets or sets the arguments passed to the callback method represented by the <see cref="T:System.AppDomainInitializer" /> delegate. The callback method is invoked when the application domain is initialized.</summary>
		/// <returns>An array of strings that is passed to the callback method represented by the <see cref="T:System.AppDomainInitializer" /> delegate, when the callback method is invoked during <see cref="T:System.AppDomain" /> initialization.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00045B83 File Offset: 0x00043D83
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x00045B8B File Offset: 0x00043D8B
		[MonoLimitation("it needs to be used to invoke the initializer within the created domain")]
		public string[] AppDomainInitializerArguments
		{
			get
			{
				return this.domain_initializer_args;
			}
			set
			{
				this.domain_initializer_args = value;
			}
		}

		/// <summary>Gets or sets an object containing security and trust information.</summary>
		/// <returns>An object that contains security and trust information. </returns>
		/// <exception cref="T:System.InvalidOperationException">The property is set to an <see cref="T:System.Security.Policy.ApplicationTrust" /> object whose application identity does not match the application identity of the <see cref="T:System.Runtime.Hosting.ActivationArguments" /> object returned by the <see cref="P:System.AppDomainSetup.ActivationArguments" /> property. No exception is thrown if the <see cref="P:System.AppDomainSetup.ActivationArguments" /> property is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The property is set to null.</exception>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00045B94 File Offset: 0x00043D94
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x00045BC4 File Offset: 0x00043DC4
		[MonoNotSupported("This property exists but not considered.")]
		public ApplicationTrust ApplicationTrust
		{
			get
			{
				if (this.application_trust != null)
				{
					return this.application_trust;
				}
				this.DeserializeNonPrimitives();
				if (this.application_trust == null)
				{
					this.application_trust = new ApplicationTrust();
				}
				return this.application_trust;
			}
			set
			{
				this.application_trust = value;
			}
		}

		/// <summary>Specifies whether the application base path and private binary path are probed when searching for assemblies to load.</summary>
		/// <returns>true if probing is not allowed; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x00045BCD File Offset: 0x00043DCD
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x00045BD5 File Offset: 0x00043DD5
		[MonoNotSupported("This property exists but not considered.")]
		public bool DisallowApplicationBaseProbing
		{
			get
			{
				return this.disallow_appbase_probe;
			}
			set
			{
				this.disallow_appbase_probe = value;
			}
		}

		/// <summary>Returns the XML configuration information set by the <see cref="M:System.AppDomainSetup.SetConfigurationBytes(System.Byte[])" /> method, which overrides the application's XML configuration information.</summary>
		/// <returns>An array that contains the XML configuration information that was set by the <see cref="M:System.AppDomainSetup.SetConfigurationBytes(System.Byte[])" /> method, or null if the <see cref="M:System.AppDomainSetup.SetConfigurationBytes(System.Byte[])" /> method has not been called.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060010ED RID: 4333 RVA: 0x00045BDE File Offset: 0x00043DDE
		[MonoNotSupported("This method exists but not considered.")]
		public byte[] GetConfigurationBytes()
		{
			if (this.configuration_bytes == null)
			{
				return null;
			}
			return this.configuration_bytes.Clone() as byte[];
		}

		/// <summary>Provides XML configuration information for the application domain, replacing the application's XML configuration information.</summary>
		/// <param name="value">An array that contains the XML configuration information to be used for the application domain.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060010EE RID: 4334 RVA: 0x00045BFA File Offset: 0x00043DFA
		[MonoNotSupported("This method exists but not considered.")]
		public void SetConfigurationBytes(byte[] value)
		{
			this.configuration_bytes = value;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00045C04 File Offset: 0x00043E04
		private void DeserializeNonPrimitives()
		{
			lock (this)
			{
				if (this.serialized_non_primitives != null)
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					MemoryStream memoryStream = new MemoryStream(this.serialized_non_primitives);
					object[] array = (object[])binaryFormatter.Deserialize(memoryStream);
					this._activationArguments = (ActivationArguments)array[0];
					this.domain_initializer = (AppDomainInitializer)array[1];
					this.application_trust = (ApplicationTrust)array[2];
					this.serialized_non_primitives = null;
				}
			}
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00045C94 File Offset: 0x00043E94
		internal void SerializeNonPrimitives()
		{
			object[] array = new object[] { this._activationArguments, this.domain_initializer, this.application_trust };
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, array);
			this.serialized_non_primitives = memoryStream.ToArray();
		}

		/// <summary>Sets the specified switches, making the application domain compatible with previous versions of the .NET Framework for the specified issues.</summary>
		/// <param name="switches">An enumerable set of string values that specify compatibility switches, or null to erase the existing compatibility switches.</param>
		// Token: 0x060010F1 RID: 4337 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[MonoTODO("not implemented, does not throw because it's used in testing moonlight")]
		public void SetCompatibilitySwitches(IEnumerable<string> switches)
		{
		}

		/// <summary>Gets or sets a value that indicates whether interface caching is disabled for interop calls in the application domain, so that a QueryInterface is performed on each call.</summary>
		/// <returns>true if interface caching is disabled for interop calls in application domains created with the current <see cref="T:System.AppDomainSetup" /> object; otherwise, false.</returns>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00045CE4 File Offset: 0x00043EE4
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00017FA9 File Offset: 0x000161A9
		public bool SandboxInterop
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
			set
			{
				ThrowStub.ThrowNotSupportedException();
			}
		}

		/// <summary>Provides the common language runtime with an alternate implementation of a string comparison function. </summary>
		/// <param name="functionName">The name of the string comparison function to override.</param>
		/// <param name="functionVersion">The function version. For .NET Framework 4.5, its value must be 1 or greater.</param>
		/// <param name="functionPointer">A pointer to the function that overrides <paramref name="functionName" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="functionName" /> is null. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="functionVersion" /> is not 1 or greater.-or-<paramref name="functionPointer" /> is <see cref="F:System.IntPtr.Zero" />. </exception>
		// Token: 0x060010F4 RID: 4340 RVA: 0x00017FA9 File Offset: 0x000161A9
		public void SetNativeFunction(string functionName, int functionVersion, IntPtr functionPointer)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400072E RID: 1838
		private string application_base;

		// Token: 0x0400072F RID: 1839
		private string application_name;

		// Token: 0x04000730 RID: 1840
		private string cache_path;

		// Token: 0x04000731 RID: 1841
		private string configuration_file;

		// Token: 0x04000732 RID: 1842
		private string dynamic_base;

		// Token: 0x04000733 RID: 1843
		private string license_file;

		// Token: 0x04000734 RID: 1844
		private string private_bin_path;

		// Token: 0x04000735 RID: 1845
		private string private_bin_path_probe;

		// Token: 0x04000736 RID: 1846
		private string shadow_copy_directories;

		// Token: 0x04000737 RID: 1847
		private string shadow_copy_files;

		// Token: 0x04000738 RID: 1848
		private bool publisher_policy;

		// Token: 0x04000739 RID: 1849
		private bool path_changed;

		// Token: 0x0400073A RID: 1850
		private LoaderOptimization loader_optimization;

		// Token: 0x0400073B RID: 1851
		private bool disallow_binding_redirects;

		// Token: 0x0400073C RID: 1852
		private bool disallow_code_downloads;

		// Token: 0x0400073D RID: 1853
		private ActivationArguments _activationArguments;

		// Token: 0x0400073E RID: 1854
		private AppDomainInitializer domain_initializer;

		// Token: 0x0400073F RID: 1855
		[NonSerialized]
		private ApplicationTrust application_trust;

		// Token: 0x04000740 RID: 1856
		private string[] domain_initializer_args;

		// Token: 0x04000741 RID: 1857
		private bool disallow_appbase_probe;

		// Token: 0x04000742 RID: 1858
		private byte[] configuration_bytes;

		// Token: 0x04000743 RID: 1859
		private byte[] serialized_non_primitives;

		// Token: 0x04000744 RID: 1860
		private string manager_assembly;

		// Token: 0x04000745 RID: 1861
		private string manager_type;

		// Token: 0x04000746 RID: 1862
		private string[] partial_visible_assemblies;
	}
}
