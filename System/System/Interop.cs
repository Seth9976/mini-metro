using System;
using System.IO;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000002 RID: 2
internal static class Interop
{
	// Token: 0x02000003 RID: 3
	internal static class Crypt32
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		internal static global::Interop.Crypt32.CRYPT_OID_INFO FindOidInfo(global::Interop.Crypt32.CryptOidInfoKeyType keyType, string key, OidGroup group, bool fallBackToAllGroups)
		{
			IntPtr intPtr = IntPtr.Zero;
			global::Interop.Crypt32.CRYPT_OID_INFO crypt_OID_INFO;
			try
			{
				if (keyType == global::Interop.Crypt32.CryptOidInfoKeyType.CRYPT_OID_INFO_OID_KEY)
				{
					intPtr = Marshal.StringToCoTaskMemAnsi(key);
				}
				else
				{
					if (keyType != global::Interop.Crypt32.CryptOidInfoKeyType.CRYPT_OID_INFO_NAME_KEY)
					{
						throw new NotSupportedException();
					}
					intPtr = Marshal.StringToCoTaskMemUni(key);
				}
				if (!global::Interop.Crypt32.OidGroupWillNotUseActiveDirectory(group))
				{
					OidGroup oidGroup = group | (OidGroup)(-2147483648);
					IntPtr intPtr2 = global::Interop.Crypt32.CryptFindOIDInfo(keyType, intPtr, oidGroup);
					if (intPtr2 != IntPtr.Zero)
					{
						return Marshal.PtrToStructure<global::Interop.Crypt32.CRYPT_OID_INFO>(intPtr2);
					}
				}
				IntPtr intPtr3 = global::Interop.Crypt32.CryptFindOIDInfo(keyType, intPtr, group);
				if (intPtr3 != IntPtr.Zero)
				{
					crypt_OID_INFO = Marshal.PtrToStructure<global::Interop.Crypt32.CRYPT_OID_INFO>(intPtr3);
				}
				else
				{
					if (fallBackToAllGroups && group != OidGroup.All)
					{
						IntPtr intPtr4 = global::Interop.Crypt32.CryptFindOIDInfo(keyType, intPtr, OidGroup.All);
						if (intPtr4 != IntPtr.Zero)
						{
							return Marshal.PtrToStructure<global::Interop.Crypt32.CRYPT_OID_INFO>(intPtr4);
						}
					}
					crypt_OID_INFO = new global::Interop.Crypt32.CRYPT_OID_INFO
					{
						AlgId = -1
					};
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
			return crypt_OID_INFO;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002138 File Offset: 0x00000338
		private static bool OidGroupWillNotUseActiveDirectory(OidGroup group)
		{
			return group == OidGroup.HashAlgorithm || group == OidGroup.EncryptionAlgorithm || group == OidGroup.PublicKeyAlgorithm || group == OidGroup.SignatureAlgorithm || group == OidGroup.Attribute || group == OidGroup.ExtensionOrAttribute || group == OidGroup.KeyDerivationFunction;
		}

		// Token: 0x06000003 RID: 3
		[DllImport("crypt32.dll", CharSet = CharSet.Unicode)]
		private static extern IntPtr CryptFindOIDInfo(global::Interop.Crypt32.CryptOidInfoKeyType dwKeyType, IntPtr pvKey, OidGroup group);

		// Token: 0x06000004 RID: 4
		[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CertFreeCertificateContext(IntPtr pCertContext);

		// Token: 0x02000004 RID: 4
		internal struct CRYPT_OID_INFO
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000005 RID: 5 RVA: 0x00002159 File Offset: 0x00000359
			public string OID
			{
				get
				{
					return Marshal.PtrToStringAnsi(this.pszOID);
				}
			}

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000006 RID: 6 RVA: 0x00002166 File Offset: 0x00000366
			public string Name
			{
				get
				{
					return Marshal.PtrToStringUni(this.pwszName);
				}
			}

			// Token: 0x04000001 RID: 1
			public int cbSize;

			// Token: 0x04000002 RID: 2
			public IntPtr pszOID;

			// Token: 0x04000003 RID: 3
			public IntPtr pwszName;

			// Token: 0x04000004 RID: 4
			public OidGroup dwGroupId;

			// Token: 0x04000005 RID: 5
			public int AlgId;

			// Token: 0x04000006 RID: 6
			public int cbData;

			// Token: 0x04000007 RID: 7
			public IntPtr pbData;
		}

		// Token: 0x02000005 RID: 5
		internal enum CryptOidInfoKeyType
		{
			// Token: 0x04000009 RID: 9
			CRYPT_OID_INFO_OID_KEY = 1,
			// Token: 0x0400000A RID: 10
			CRYPT_OID_INFO_NAME_KEY,
			// Token: 0x0400000B RID: 11
			CRYPT_OID_INFO_ALGID_KEY,
			// Token: 0x0400000C RID: 12
			CRYPT_OID_INFO_SIGN_KEY,
			// Token: 0x0400000D RID: 13
			CRYPT_OID_INFO_CNG_ALGID_KEY,
			// Token: 0x0400000E RID: 14
			CRYPT_OID_INFO_CNG_SIGN_KEY
		}
	}

	// Token: 0x02000006 RID: 6
	internal enum BOOL
	{
		// Token: 0x04000010 RID: 16
		FALSE,
		// Token: 0x04000011 RID: 17
		TRUE
	}

	// Token: 0x02000007 RID: 7
	internal enum SECURITY_STATUS
	{
		// Token: 0x04000013 RID: 19
		OK,
		// Token: 0x04000014 RID: 20
		ContinueNeeded = 590610,
		// Token: 0x04000015 RID: 21
		CompleteNeeded,
		// Token: 0x04000016 RID: 22
		CompAndContinue,
		// Token: 0x04000017 RID: 23
		ContextExpired = 590615,
		// Token: 0x04000018 RID: 24
		CredentialsNeeded = 590624,
		// Token: 0x04000019 RID: 25
		Renegotiate,
		// Token: 0x0400001A RID: 26
		OutOfMemory = -2146893056,
		// Token: 0x0400001B RID: 27
		InvalidHandle,
		// Token: 0x0400001C RID: 28
		Unsupported,
		// Token: 0x0400001D RID: 29
		TargetUnknown,
		// Token: 0x0400001E RID: 30
		InternalError,
		// Token: 0x0400001F RID: 31
		PackageNotFound,
		// Token: 0x04000020 RID: 32
		NotOwner,
		// Token: 0x04000021 RID: 33
		CannotInstall,
		// Token: 0x04000022 RID: 34
		InvalidToken,
		// Token: 0x04000023 RID: 35
		CannotPack,
		// Token: 0x04000024 RID: 36
		QopNotSupported,
		// Token: 0x04000025 RID: 37
		NoImpersonation,
		// Token: 0x04000026 RID: 38
		LogonDenied,
		// Token: 0x04000027 RID: 39
		UnknownCredentials,
		// Token: 0x04000028 RID: 40
		NoCredentials,
		// Token: 0x04000029 RID: 41
		MessageAltered,
		// Token: 0x0400002A RID: 42
		OutOfSequence,
		// Token: 0x0400002B RID: 43
		NoAuthenticatingAuthority,
		// Token: 0x0400002C RID: 44
		IncompleteMessage = -2146893032,
		// Token: 0x0400002D RID: 45
		IncompleteCredentials = -2146893024,
		// Token: 0x0400002E RID: 46
		BufferNotEnough,
		// Token: 0x0400002F RID: 47
		WrongPrincipal,
		// Token: 0x04000030 RID: 48
		TimeSkew = -2146893020,
		// Token: 0x04000031 RID: 49
		UntrustedRoot,
		// Token: 0x04000032 RID: 50
		IllegalMessage,
		// Token: 0x04000033 RID: 51
		CertUnknown,
		// Token: 0x04000034 RID: 52
		CertExpired,
		// Token: 0x04000035 RID: 53
		AlgorithmMismatch = -2146893007,
		// Token: 0x04000036 RID: 54
		SecurityQosFailed,
		// Token: 0x04000037 RID: 55
		SmartcardLogonRequired = -2146892994,
		// Token: 0x04000038 RID: 56
		UnsupportedPreauth = -2146892989,
		// Token: 0x04000039 RID: 57
		BadBinding = -2146892986,
		// Token: 0x0400003A RID: 58
		DowngradeDetected = -2146892976,
		// Token: 0x0400003B RID: 59
		ApplicationProtocolMismatch = -2146892953
	}

	// Token: 0x02000008 RID: 8
	internal enum ApplicationProtocolNegotiationStatus
	{
		// Token: 0x0400003D RID: 61
		None,
		// Token: 0x0400003E RID: 62
		Success,
		// Token: 0x0400003F RID: 63
		SelectedClientOnly
	}

	// Token: 0x02000009 RID: 9
	internal enum ApplicationProtocolNegotiationExt
	{
		// Token: 0x04000041 RID: 65
		None,
		// Token: 0x04000042 RID: 66
		NPN,
		// Token: 0x04000043 RID: 67
		ALPN
	}

	// Token: 0x0200000A RID: 10
	[StructLayout(0)]
	internal class SecPkgContext_ApplicationProtocol
	{
		// Token: 0x04000044 RID: 68
		public global::Interop.ApplicationProtocolNegotiationStatus ProtoNegoStatus;

		// Token: 0x04000045 RID: 69
		public global::Interop.ApplicationProtocolNegotiationExt ProtoNegoExt;

		// Token: 0x04000046 RID: 70
		public byte ProtocolIdSize;

		// Token: 0x04000047 RID: 71
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public byte[] ProtocolId;
	}

	// Token: 0x0200000B RID: 11
	internal class Kernel32
	{
		// Token: 0x06000007 RID: 7
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CloseHandle(IntPtr handle);

		// Token: 0x06000008 RID: 8
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Unicode, EntryPoint = "CreateFileW", ExactSpelling = true, SetLastError = true)]
		private unsafe static extern IntPtr CreateFilePrivate(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, global::Interop.Kernel32.SECURITY_ATTRIBUTES* securityAttrs, FileMode dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile);

		// Token: 0x06000009 RID: 9 RVA: 0x00002174 File Offset: 0x00000374
		internal static SafeFileHandle CreateFile(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			IntPtr intPtr = global::Interop.Kernel32.CreateFile_IntPtr(lpFileName, dwDesiredAccess, dwShareMode, dwCreationDisposition, dwFlagsAndAttributes);
			SafeFileHandle safeFileHandle;
			try
			{
				safeFileHandle = new SafeFileHandle(intPtr, true);
			}
			catch
			{
				global::Interop.Kernel32.CloseHandle(intPtr);
				throw;
			}
			return safeFileHandle;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021B4 File Offset: 0x000003B4
		internal static IntPtr CreateFile_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			lpFileName = global::System.IO.PathInternal.EnsureExtendedPrefixIfNeeded(lpFileName);
			return global::Interop.Kernel32.CreateFilePrivate(lpFileName, dwDesiredAccess, dwShareMode, null, dwCreationDisposition, dwFlagsAndAttributes, IntPtr.Zero);
		}

		// Token: 0x0600000B RID: 11
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal unsafe static extern bool ReadDirectoryChangesW(SafeFileHandle hDirectory, byte[] lpBuffer, uint nBufferLength, [MarshalAs(UnmanagedType.Bool)] bool bWatchSubtree, int dwNotifyFilter, out int lpBytesReturned, NativeOverlapped* lpOverlapped, IntPtr lpCompletionRoutine);

		// Token: 0x0200000C RID: 12
		internal struct SECURITY_ATTRIBUTES
		{
			// Token: 0x04000048 RID: 72
			internal uint nLength;

			// Token: 0x04000049 RID: 73
			internal IntPtr lpSecurityDescriptor;

			// Token: 0x0400004A RID: 74
			internal global::Interop.BOOL bInheritHandle;
		}
	}

	// Token: 0x0200000D RID: 13
	internal static class SspiCli
	{
		// Token: 0x0600000C RID: 12
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int EncryptMessage(ref global::Interop.SspiCli.CredHandle contextHandle, [In] uint qualityOfProtection, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc inputOutput, [In] uint sequenceNumber);

		// Token: 0x0600000D RID: 13
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int DecryptMessage([In] ref global::Interop.SspiCli.CredHandle contextHandle, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc inputOutput, [In] uint sequenceNumber, uint* qualityOfProtection);

		// Token: 0x0600000E RID: 14
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int QuerySecurityContextToken(ref global::Interop.SspiCli.CredHandle phContext, out SecurityContextTokenHandle handle);

		// Token: 0x0600000F RID: 15
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int FreeContextBuffer([In] IntPtr contextBuffer);

		// Token: 0x06000010 RID: 16
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int FreeCredentialsHandle(ref global::Interop.SspiCli.CredHandle handlePtr);

		// Token: 0x06000011 RID: 17
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int DeleteSecurityContext(ref global::Interop.SspiCli.CredHandle handlePtr);

		// Token: 0x06000012 RID: 18
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int AcceptSecurityContext(ref global::Interop.SspiCli.CredHandle credentialHandle, [In] void* inContextPtr, [In] global::Interop.SspiCli.SecBufferDesc* inputBuffer, [In] global::Interop.SspiCli.ContextFlags inFlags, [In] global::Interop.SspiCli.Endianness endianness, ref global::Interop.SspiCli.CredHandle outContextPtr, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc outputBuffer, [In] [Out] ref global::Interop.SspiCli.ContextFlags attributes, out long timeStamp);

		// Token: 0x06000013 RID: 19
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int QueryContextAttributesW(ref global::Interop.SspiCli.CredHandle contextHandle, [In] global::Interop.SspiCli.ContextAttribute attribute, [In] void* buffer);

		// Token: 0x06000014 RID: 20
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int SetContextAttributesW(ref global::Interop.SspiCli.CredHandle contextHandle, [In] global::Interop.SspiCli.ContextAttribute attribute, [In] byte[] buffer, [In] int bufferSize);

		// Token: 0x06000015 RID: 21
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int EnumerateSecurityPackagesW(out int pkgnum, out SafeFreeContextBuffer_SECURITY handle);

		// Token: 0x06000016 RID: 22
		[DllImport("sspicli.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int AcquireCredentialsHandleW([In] string principal, [In] string moduleName, [In] int usage, [In] void* logonID, [In] ref global::Interop.SspiCli.SEC_WINNT_AUTH_IDENTITY_W authdata, [In] void* keyCallback, [In] void* keyArgument, ref global::Interop.SspiCli.CredHandle handlePtr, out long timeStamp);

		// Token: 0x06000017 RID: 23
		[DllImport("sspicli.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int AcquireCredentialsHandleW([In] string principal, [In] string moduleName, [In] int usage, [In] void* logonID, [In] IntPtr zero, [In] void* keyCallback, [In] void* keyArgument, ref global::Interop.SspiCli.CredHandle handlePtr, out long timeStamp);

		// Token: 0x06000018 RID: 24
		[DllImport("sspicli.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int AcquireCredentialsHandleW([In] string principal, [In] string moduleName, [In] int usage, [In] void* logonID, [In] SafeSspiAuthDataHandle authdata, [In] void* keyCallback, [In] void* keyArgument, ref global::Interop.SspiCli.CredHandle handlePtr, out long timeStamp);

		// Token: 0x06000019 RID: 25
		[DllImport("sspicli.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int AcquireCredentialsHandleW([In] string principal, [In] string moduleName, [In] int usage, [In] void* logonID, [In] ref global::Interop.SspiCli.SCHANNEL_CRED authData, [In] void* keyCallback, [In] void* keyArgument, ref global::Interop.SspiCli.CredHandle handlePtr, out long timeStamp);

		// Token: 0x0600001A RID: 26
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int InitializeSecurityContextW(ref global::Interop.SspiCli.CredHandle credentialHandle, [In] void* inContextPtr, [In] byte* targetName, [In] global::Interop.SspiCli.ContextFlags inFlags, [In] int reservedI, [In] global::Interop.SspiCli.Endianness endianness, [In] global::Interop.SspiCli.SecBufferDesc* inputBuffer, [In] int reservedII, ref global::Interop.SspiCli.CredHandle outContextPtr, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc outputBuffer, [In] [Out] ref global::Interop.SspiCli.ContextFlags attributes, out long timeStamp);

		// Token: 0x0600001B RID: 27
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int CompleteAuthToken([In] void* inContextPtr, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc inputBuffers);

		// Token: 0x0600001C RID: 28
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int ApplyControlToken([In] void* inContextPtr, [In] [Out] ref global::Interop.SspiCli.SecBufferDesc inputBuffers);

		// Token: 0x0600001D RID: 29
		[DllImport("sspicli.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern global::Interop.SECURITY_STATUS SspiFreeAuthIdentity([In] IntPtr authData);

		// Token: 0x0600001E RID: 30
		[DllImport("sspicli.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal static extern global::Interop.SECURITY_STATUS SspiEncodeStringsAsAuthIdentity([In] string userName, [In] string domainName, [In] string password, out SafeSspiAuthDataHandle authData);

		// Token: 0x0200000E RID: 14
		[StructLayout(0, Pack = 1)]
		internal struct CredHandle
		{
			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600001F RID: 31 RVA: 0x000021D0 File Offset: 0x000003D0
			public bool IsZero
			{
				get
				{
					return this.dwLower == IntPtr.Zero && this.dwUpper == IntPtr.Zero;
				}
			}

			// Token: 0x06000020 RID: 32 RVA: 0x000021F6 File Offset: 0x000003F6
			internal void SetToInvalid()
			{
				this.dwLower = IntPtr.Zero;
				this.dwUpper = IntPtr.Zero;
			}

			// Token: 0x06000021 RID: 33 RVA: 0x0000220E File Offset: 0x0000040E
			public override string ToString()
			{
				return this.dwLower.ToString("x") + ":" + this.dwUpper.ToString("x");
			}

			// Token: 0x0400004B RID: 75
			private IntPtr dwLower;

			// Token: 0x0400004C RID: 76
			private IntPtr dwUpper;
		}

		// Token: 0x0200000F RID: 15
		internal enum ContextAttribute
		{
			// Token: 0x0400004E RID: 78
			SECPKG_ATTR_SIZES,
			// Token: 0x0400004F RID: 79
			SECPKG_ATTR_NAMES,
			// Token: 0x04000050 RID: 80
			SECPKG_ATTR_LIFESPAN,
			// Token: 0x04000051 RID: 81
			SECPKG_ATTR_DCE_INFO,
			// Token: 0x04000052 RID: 82
			SECPKG_ATTR_STREAM_SIZES,
			// Token: 0x04000053 RID: 83
			SECPKG_ATTR_AUTHORITY = 6,
			// Token: 0x04000054 RID: 84
			SECPKG_ATTR_PACKAGE_INFO = 10,
			// Token: 0x04000055 RID: 85
			SECPKG_ATTR_NEGOTIATION_INFO = 12,
			// Token: 0x04000056 RID: 86
			SECPKG_ATTR_UNIQUE_BINDINGS = 25,
			// Token: 0x04000057 RID: 87
			SECPKG_ATTR_ENDPOINT_BINDINGS,
			// Token: 0x04000058 RID: 88
			SECPKG_ATTR_CLIENT_SPECIFIED_TARGET,
			// Token: 0x04000059 RID: 89
			SECPKG_ATTR_APPLICATION_PROTOCOL = 35,
			// Token: 0x0400005A RID: 90
			SECPKG_ATTR_REMOTE_CERT_CONTEXT = 83,
			// Token: 0x0400005B RID: 91
			SECPKG_ATTR_LOCAL_CERT_CONTEXT,
			// Token: 0x0400005C RID: 92
			SECPKG_ATTR_ROOT_STORE,
			// Token: 0x0400005D RID: 93
			SECPKG_ATTR_ISSUER_LIST_EX = 89,
			// Token: 0x0400005E RID: 94
			SECPKG_ATTR_CONNECTION_INFO,
			// Token: 0x0400005F RID: 95
			SECPKG_ATTR_UI_INFO = 104
		}

		// Token: 0x02000010 RID: 16
		[Flags]
		internal enum ContextFlags
		{
			// Token: 0x04000061 RID: 97
			Zero = 0,
			// Token: 0x04000062 RID: 98
			Delegate = 1,
			// Token: 0x04000063 RID: 99
			MutualAuth = 2,
			// Token: 0x04000064 RID: 100
			ReplayDetect = 4,
			// Token: 0x04000065 RID: 101
			SequenceDetect = 8,
			// Token: 0x04000066 RID: 102
			Confidentiality = 16,
			// Token: 0x04000067 RID: 103
			UseSessionKey = 32,
			// Token: 0x04000068 RID: 104
			AllocateMemory = 256,
			// Token: 0x04000069 RID: 105
			Connection = 2048,
			// Token: 0x0400006A RID: 106
			InitExtendedError = 16384,
			// Token: 0x0400006B RID: 107
			AcceptExtendedError = 32768,
			// Token: 0x0400006C RID: 108
			InitStream = 32768,
			// Token: 0x0400006D RID: 109
			AcceptStream = 65536,
			// Token: 0x0400006E RID: 110
			InitIntegrity = 65536,
			// Token: 0x0400006F RID: 111
			AcceptIntegrity = 131072,
			// Token: 0x04000070 RID: 112
			InitManualCredValidation = 524288,
			// Token: 0x04000071 RID: 113
			InitUseSuppliedCreds = 128,
			// Token: 0x04000072 RID: 114
			InitIdentify = 131072,
			// Token: 0x04000073 RID: 115
			AcceptIdentify = 524288,
			// Token: 0x04000074 RID: 116
			ProxyBindings = 67108864,
			// Token: 0x04000075 RID: 117
			AllowMissingBindings = 268435456,
			// Token: 0x04000076 RID: 118
			UnverifiedTargetName = 536870912
		}

		// Token: 0x02000011 RID: 17
		internal enum Endianness
		{
			// Token: 0x04000078 RID: 120
			SECURITY_NETWORK_DREP,
			// Token: 0x04000079 RID: 121
			SECURITY_NATIVE_DREP = 16
		}

		// Token: 0x02000012 RID: 18
		internal enum CredentialUse
		{
			// Token: 0x0400007B RID: 123
			SECPKG_CRED_INBOUND = 1,
			// Token: 0x0400007C RID: 124
			SECPKG_CRED_OUTBOUND,
			// Token: 0x0400007D RID: 125
			SECPKG_CRED_BOTH
		}

		// Token: 0x02000013 RID: 19
		internal struct SecPkgContext_IssuerListInfoEx
		{
			// Token: 0x06000022 RID: 34 RVA: 0x0000223C File Offset: 0x0000043C
			public unsafe SecPkgContext_IssuerListInfoEx(SafeHandle handle, byte[] nativeBuffer)
			{
				this.aIssuers = handle;
				fixed (byte[] array = nativeBuffer)
				{
					byte* ptr;
					if (nativeBuffer == null || array.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &array[0];
					}
					this.cIssuers = *(uint*)(ptr + IntPtr.Size);
				}
			}

			// Token: 0x0400007E RID: 126
			public SafeHandle aIssuers;

			// Token: 0x0400007F RID: 127
			public uint cIssuers;
		}

		// Token: 0x02000014 RID: 20
		internal struct SCHANNEL_CRED
		{
			// Token: 0x04000080 RID: 128
			public int dwVersion;

			// Token: 0x04000081 RID: 129
			public int cCreds;

			// Token: 0x04000082 RID: 130
			public IntPtr paCred;

			// Token: 0x04000083 RID: 131
			public IntPtr hRootStore;

			// Token: 0x04000084 RID: 132
			public int cMappers;

			// Token: 0x04000085 RID: 133
			public IntPtr aphMappers;

			// Token: 0x04000086 RID: 134
			public int cSupportedAlgs;

			// Token: 0x04000087 RID: 135
			public IntPtr palgSupportedAlgs;

			// Token: 0x04000088 RID: 136
			public int grbitEnabledProtocols;

			// Token: 0x04000089 RID: 137
			public int dwMinimumCipherStrength;

			// Token: 0x0400008A RID: 138
			public int dwMaximumCipherStrength;

			// Token: 0x0400008B RID: 139
			public int dwSessionLifespan;

			// Token: 0x0400008C RID: 140
			public global::Interop.SspiCli.SCHANNEL_CRED.Flags dwFlags;

			// Token: 0x0400008D RID: 141
			public int reserved;

			// Token: 0x02000015 RID: 21
			[Flags]
			public enum Flags
			{
				// Token: 0x0400008F RID: 143
				Zero = 0,
				// Token: 0x04000090 RID: 144
				SCH_CRED_NO_SYSTEM_MAPPER = 2,
				// Token: 0x04000091 RID: 145
				SCH_CRED_NO_SERVERNAME_CHECK = 4,
				// Token: 0x04000092 RID: 146
				SCH_CRED_MANUAL_CRED_VALIDATION = 8,
				// Token: 0x04000093 RID: 147
				SCH_CRED_NO_DEFAULT_CREDS = 16,
				// Token: 0x04000094 RID: 148
				SCH_CRED_AUTO_CRED_VALIDATION = 32,
				// Token: 0x04000095 RID: 149
				SCH_SEND_AUX_RECORD = 2097152,
				// Token: 0x04000096 RID: 150
				SCH_USE_STRONG_CRYPTO = 4194304
			}
		}

		// Token: 0x02000016 RID: 22
		internal struct SecBuffer
		{
			// Token: 0x04000097 RID: 151
			public int cbBuffer;

			// Token: 0x04000098 RID: 152
			public SecurityBufferType BufferType;

			// Token: 0x04000099 RID: 153
			public IntPtr pvBuffer;

			// Token: 0x0400009A RID: 154
			public static readonly int Size = sizeof(global::Interop.SspiCli.SecBuffer);
		}

		// Token: 0x02000017 RID: 23
		internal struct SecBufferDesc
		{
			// Token: 0x06000024 RID: 36 RVA: 0x00002285 File Offset: 0x00000485
			public SecBufferDesc(int count)
			{
				this.ulVersion = 0;
				this.cBuffers = count;
				this.pBuffers = null;
			}

			// Token: 0x0400009B RID: 155
			public readonly int ulVersion;

			// Token: 0x0400009C RID: 156
			public readonly int cBuffers;

			// Token: 0x0400009D RID: 157
			public unsafe void* pBuffers;
		}

		// Token: 0x02000018 RID: 24
		[StructLayout(0, CharSet = CharSet.Unicode)]
		internal struct SEC_WINNT_AUTH_IDENTITY_W
		{
			// Token: 0x0400009E RID: 158
			internal string User;

			// Token: 0x0400009F RID: 159
			internal int UserLength;

			// Token: 0x040000A0 RID: 160
			internal string Domain;

			// Token: 0x040000A1 RID: 161
			internal int DomainLength;

			// Token: 0x040000A2 RID: 162
			internal string Password;

			// Token: 0x040000A3 RID: 163
			internal int PasswordLength;

			// Token: 0x040000A4 RID: 164
			internal int Flags;
		}
	}
}
