using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine.Bindings;
using UnityEngineInternal;

namespace UnityEngine.Networking
{
	// Token: 0x0200000D RID: 13
	[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
	[StructLayout(0)]
	public class UnityWebRequest : IDisposable
	{
		// Token: 0x0600004D RID: 77
		[NativeMethod(IsThreadSafe = true)]
		[NativeConditional("ENABLE_UNITYWEBREQUEST")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetWebErrorString(UnityWebRequest.UnityWebRequestError err);

		// Token: 0x0600004E RID: 78
		[VisibleToOtherModules]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string GetHTTPStatusString(long responseCode);

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002F86 File Offset: 0x00001186
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002F8E File Offset: 0x0000118E
		public bool disposeCertificateHandlerOnDispose { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002F97 File Offset: 0x00001197
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002F9F File Offset: 0x0000119F
		public bool disposeDownloadHandlerOnDispose { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002FA8 File Offset: 0x000011A8
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002FB0 File Offset: 0x000011B0
		public bool disposeUploadHandlerOnDispose { get; set; }

		// Token: 0x06000055 RID: 85
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr Create();

		// Token: 0x06000056 RID: 86
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Release();

		// Token: 0x06000057 RID: 87 RVA: 0x00002FBC File Offset: 0x000011BC
		internal void InternalDestroy()
		{
			bool flag = this.m_Ptr != IntPtr.Zero;
			if (flag)
			{
				this.Abort();
				this.Release();
				this.m_Ptr = IntPtr.Zero;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002FF9 File Offset: 0x000011F9
		private void InternalSetDefaults()
		{
			this.disposeDownloadHandlerOnDispose = true;
			this.disposeUploadHandlerOnDispose = true;
			this.disposeCertificateHandlerOnDispose = true;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003014 File Offset: 0x00001214
		public UnityWebRequest()
		{
			this.m_Ptr = UnityWebRequest.Create();
			this.InternalSetDefaults();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003030 File Offset: 0x00001230
		public UnityWebRequest(string url)
		{
			this.m_Ptr = UnityWebRequest.Create();
			this.InternalSetDefaults();
			this.url = url;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003054 File Offset: 0x00001254
		public UnityWebRequest(string url, string method)
		{
			this.m_Ptr = UnityWebRequest.Create();
			this.InternalSetDefaults();
			this.url = url;
			this.method = method;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003080 File Offset: 0x00001280
		public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
		{
			this.m_Ptr = UnityWebRequest.Create();
			this.InternalSetDefaults();
			this.url = url;
			this.method = method;
			this.downloadHandler = downloadHandler;
			this.uploadHandler = uploadHandler;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000030C0 File Offset: 0x000012C0
		~UnityWebRequest()
		{
			this.DisposeHandlers();
			this.InternalDestroy();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000030F8 File Offset: 0x000012F8
		public void Dispose()
		{
			this.DisposeHandlers();
			this.InternalDestroy();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003110 File Offset: 0x00001310
		private void DisposeHandlers()
		{
			bool disposeDownloadHandlerOnDispose = this.disposeDownloadHandlerOnDispose;
			if (disposeDownloadHandlerOnDispose)
			{
				DownloadHandler downloadHandler = this.downloadHandler;
				bool flag = downloadHandler != null;
				if (flag)
				{
					downloadHandler.Dispose();
				}
			}
			bool disposeUploadHandlerOnDispose = this.disposeUploadHandlerOnDispose;
			if (disposeUploadHandlerOnDispose)
			{
				UploadHandler uploadHandler = this.uploadHandler;
				bool flag2 = uploadHandler != null;
				if (flag2)
				{
					uploadHandler.Dispose();
				}
			}
			bool disposeCertificateHandlerOnDispose = this.disposeCertificateHandlerOnDispose;
			if (disposeCertificateHandlerOnDispose)
			{
				CertificateHandler certificateHandler = this.certificateHandler;
				bool flag3 = certificateHandler != null;
				if (flag3)
				{
					certificateHandler.Dispose();
				}
			}
		}

		// Token: 0x06000060 RID: 96
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern UnityWebRequestAsyncOperation BeginWebRequest();

		// Token: 0x06000061 RID: 97 RVA: 0x00003198 File Offset: 0x00001398
		public UnityWebRequestAsyncOperation SendWebRequest()
		{
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = this.BeginWebRequest();
			bool flag = unityWebRequestAsyncOperation != null;
			if (flag)
			{
				unityWebRequestAsyncOperation.webRequest = this;
			}
			return unityWebRequestAsyncOperation;
		}

		// Token: 0x06000062 RID: 98
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Abort();

		// Token: 0x06000063 RID: 99
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError SetMethod(UnityWebRequest.UnityWebRequestMethod methodType);

		// Token: 0x06000064 RID: 100 RVA: 0x000031C4 File Offset: 0x000013C4
		internal void InternalSetMethod(UnityWebRequest.UnityWebRequestMethod methodType)
		{
			bool flag = !this.isModifiable;
			if (flag)
			{
				throw new InvalidOperationException("UnityWebRequest has already been sent and its request method can no longer be altered");
			}
			UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetMethod(methodType);
			bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
			if (flag2)
			{
				throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
			}
		}

		// Token: 0x06000065 RID: 101
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError SetCustomMethod(string customMethodName);

		// Token: 0x06000066 RID: 102 RVA: 0x00003208 File Offset: 0x00001408
		internal void InternalSetCustomMethod(string customMethodName)
		{
			bool flag = !this.isModifiable;
			if (flag)
			{
				throw new InvalidOperationException("UnityWebRequest has already been sent and its request method can no longer be altered");
			}
			UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetCustomMethod(customMethodName);
			bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
			if (flag2)
			{
				throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
			}
		}

		// Token: 0x17000015 RID: 21
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000324C File Offset: 0x0000144C
		public string method
		{
			set
			{
				bool flag = string.IsNullOrEmpty(value);
				if (flag)
				{
					throw new ArgumentException("Cannot set a UnityWebRequest's method to an empty or null string");
				}
				string text = value.ToUpper();
				string text2 = text;
				if (!(text2 == "GET"))
				{
					if (!(text2 == "POST"))
					{
						if (!(text2 == "PUT"))
						{
							if (!(text2 == "HEAD"))
							{
								this.InternalSetCustomMethod(value.ToUpper());
							}
							else
							{
								this.InternalSetMethod(UnityWebRequest.UnityWebRequestMethod.Head);
							}
						}
						else
						{
							this.InternalSetMethod(UnityWebRequest.UnityWebRequestMethod.Put);
						}
					}
					else
					{
						this.InternalSetMethod(UnityWebRequest.UnityWebRequestMethod.Post);
					}
				}
				else
				{
					this.InternalSetMethod(UnityWebRequest.UnityWebRequestMethod.Get);
				}
			}
		}

		// Token: 0x06000068 RID: 104
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError GetError();

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000032E8 File Offset: 0x000014E8
		public string error
		{
			get
			{
				UnityWebRequest.Result result = this.result;
				UnityWebRequest.Result result2 = result;
				string text;
				if (result2 > UnityWebRequest.Result.Success)
				{
					if (result2 != UnityWebRequest.Result.ProtocolError)
					{
						text = UnityWebRequest.GetWebErrorString(this.GetError());
					}
					else
					{
						text = string.Format("HTTP/1.1 {0} {1}", this.responseCode, UnityWebRequest.GetHTTPStatusString(this.responseCode));
					}
				}
				else
				{
					text = null;
				}
				return text;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003344 File Offset: 0x00001544
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000335C File Offset: 0x0000155C
		public string url
		{
			get
			{
				return this.GetUrl();
			}
			set
			{
				string text = "https://localhost/";
				this.InternalSetUrl(WebRequestUtils.MakeInitialUrl(value, text));
			}
		}

		// Token: 0x0600006C RID: 108
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string GetUrl();

		// Token: 0x0600006D RID: 109
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError SetUrl(string url);

		// Token: 0x0600006E RID: 110 RVA: 0x00003380 File Offset: 0x00001580
		private void InternalSetUrl(string url)
		{
			bool flag = !this.isModifiable;
			if (flag)
			{
				throw new InvalidOperationException("UnityWebRequest has already been sent and its URL cannot be altered");
			}
			UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetUrl(url);
			bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
			if (flag2)
			{
				throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006F RID: 111
		public extern long responseCode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000070 RID: 112
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern float GetUploadProgress();

		// Token: 0x06000071 RID: 113
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool IsExecuting();

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000033C4 File Offset: 0x000015C4
		public float uploadProgress
		{
			get
			{
				bool flag = !this.IsExecuting() && !this.isDone;
				float num;
				if (flag)
				{
					num = -1f;
				}
				else
				{
					num = this.GetUploadProgress();
				}
				return num;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000073 RID: 115
		public extern bool isModifiable
		{
			[NativeMethod("IsModifiable")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000033FC File Offset: 0x000015FC
		public bool isDone
		{
			get
			{
				return this.result > UnityWebRequest.Result.InProgress;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000075 RID: 117
		public extern UnityWebRequest.Result result
		{
			[NativeMethod("GetResult")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000076 RID: 118
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern float GetDownloadProgress();

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003418 File Offset: 0x00001618
		public float downloadProgress
		{
			get
			{
				bool flag = !this.IsExecuting() && !this.isDone;
				float num;
				if (flag)
				{
					num = -1f;
				}
				else
				{
					num = this.GetDownloadProgress();
				}
				return num;
			}
		}

		// Token: 0x06000078 RID: 120
		[NativeMethod("SetRequestHeader")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern UnityWebRequest.UnityWebRequestError InternalSetRequestHeader(string name, string value);

		// Token: 0x06000079 RID: 121 RVA: 0x00003450 File Offset: 0x00001650
		public void SetRequestHeader(string name, string value)
		{
			bool flag = string.IsNullOrEmpty(name);
			if (flag)
			{
				throw new ArgumentException("Cannot set a Request Header with a null or empty name");
			}
			bool flag2 = value == null;
			if (flag2)
			{
				throw new ArgumentException("Cannot set a Request header with a null");
			}
			bool flag3 = !this.isModifiable;
			if (flag3)
			{
				throw new InvalidOperationException("UnityWebRequest has already been sent and its request headers cannot be altered");
			}
			UnityWebRequest.UnityWebRequestError unityWebRequestError = this.InternalSetRequestHeader(name, value);
			bool flag4 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
			if (flag4)
			{
				throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
			}
		}

		// Token: 0x0600007A RID: 122
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError SetUploadHandler(UploadHandler uh);

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000034C0 File Offset: 0x000016C0
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000034D8 File Offset: 0x000016D8
		public UploadHandler uploadHandler
		{
			get
			{
				return this.m_UploadHandler;
			}
			set
			{
				bool flag = !this.isModifiable;
				if (flag)
				{
					throw new InvalidOperationException("UnityWebRequest has already been sent; cannot modify the upload handler");
				}
				UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetUploadHandler(value);
				bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
				if (flag2)
				{
					throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
				}
				this.m_UploadHandler = value;
			}
		}

		// Token: 0x0600007D RID: 125
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern UnityWebRequest.UnityWebRequestError SetDownloadHandler(DownloadHandler dh);

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003524 File Offset: 0x00001724
		// (set) Token: 0x0600007F RID: 127 RVA: 0x0000353C File Offset: 0x0000173C
		public DownloadHandler downloadHandler
		{
			get
			{
				return this.m_DownloadHandler;
			}
			set
			{
				bool flag = !this.isModifiable;
				if (flag)
				{
					throw new InvalidOperationException("UnityWebRequest has already been sent; cannot modify the download handler");
				}
				UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetDownloadHandler(value);
				bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
				if (flag2)
				{
					throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
				}
				this.m_DownloadHandler = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003588 File Offset: 0x00001788
		public CertificateHandler certificateHandler
		{
			get
			{
				return this.m_CertificateHandler;
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000035A0 File Offset: 0x000017A0
		public static UnityWebRequest Get(string uri)
		{
			return new UnityWebRequest(uri, "GET", new DownloadHandlerBuffer(), null);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000035C8 File Offset: 0x000017C8
		public static UnityWebRequest Put(string uri, byte[] bodyData)
		{
			return new UnityWebRequest(uri, "PUT", new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyData));
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000035F4 File Offset: 0x000017F4
		public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections)
		{
			byte[] array = UnityWebRequest.GenerateBoundary();
			return UnityWebRequest.Post(uri, multipartFormSections, array);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003614 File Offset: 0x00001814
		public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections, byte[] boundary)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, multipartFormSections, boundary);
			return unityWebRequest;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000363C File Offset: 0x0000183C
		private static void SetupPost(UnityWebRequest request, List<IMultipartFormSection> multipartFormSections, byte[] boundary)
		{
			request.downloadHandler = new DownloadHandlerBuffer();
			byte[] array = null;
			bool flag = multipartFormSections != null && multipartFormSections.Count != 0;
			if (flag)
			{
				array = UnityWebRequest.SerializeFormSections(multipartFormSections, boundary);
			}
			bool flag2 = array == null;
			if (!flag2)
			{
				request.uploadHandler = new UploadHandlerRaw(array)
				{
					contentType = "multipart/form-data; boundary=" + Encoding.UTF8.GetString(boundary, 0, boundary.Length)
				};
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036AC File Offset: 0x000018AC
		public static string EscapeURL(string s)
		{
			return UnityWebRequest.EscapeURL(s, Encoding.UTF8);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000036CC File Offset: 0x000018CC
		public static string EscapeURL(string s, Encoding e)
		{
			bool flag = s == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				bool flag2 = s == "";
				if (flag2)
				{
					text = "";
				}
				else
				{
					bool flag3 = e == null;
					if (flag3)
					{
						text = null;
					}
					else
					{
						byte[] bytes = e.GetBytes(s);
						byte[] array = WWWTranscoder.URLEncode(bytes);
						text = e.GetString(array);
					}
				}
			}
			return text;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003728 File Offset: 0x00001928
		public static byte[] SerializeFormSections(List<IMultipartFormSection> multipartFormSections, byte[] boundary)
		{
			bool flag = multipartFormSections == null || multipartFormSections.Count == 0;
			byte[] array;
			if (flag)
			{
				array = null;
			}
			else
			{
				byte[] bytes = Encoding.UTF8.GetBytes("\r\n");
				byte[] bytes2 = WWWForm.DefaultEncoding.GetBytes("--");
				int num = 0;
				foreach (IMultipartFormSection multipartFormSection in multipartFormSections)
				{
					num += 64 + multipartFormSection.sectionData.Length;
				}
				List<byte> list = new List<byte>(num);
				foreach (IMultipartFormSection multipartFormSection2 in multipartFormSections)
				{
					string text = "form-data";
					string sectionName = multipartFormSection2.sectionName;
					string fileName = multipartFormSection2.fileName;
					string text2 = "Content-Disposition: " + text;
					bool flag2 = !string.IsNullOrEmpty(sectionName);
					if (flag2)
					{
						text2 = text2 + "; name=\"" + sectionName + "\"";
					}
					bool flag3 = !string.IsNullOrEmpty(fileName);
					if (flag3)
					{
						text2 = text2 + "; filename=\"" + fileName + "\"";
					}
					text2 += "\r\n";
					string contentType = multipartFormSection2.contentType;
					bool flag4 = !string.IsNullOrEmpty(contentType);
					if (flag4)
					{
						text2 = text2 + "Content-Type: " + contentType + "\r\n";
					}
					list.AddRange(bytes);
					list.AddRange(bytes2);
					list.AddRange(boundary);
					list.AddRange(bytes);
					list.AddRange(Encoding.UTF8.GetBytes(text2));
					list.AddRange(bytes);
					list.AddRange(multipartFormSection2.sectionData);
				}
				list.AddRange(bytes);
				list.AddRange(bytes2);
				list.AddRange(boundary);
				list.AddRange(bytes2);
				list.AddRange(bytes);
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003958 File Offset: 0x00001B58
		public static byte[] GenerateBoundary()
		{
			byte[] array = new byte[40];
			for (int i = 0; i < 40; i++)
			{
				int num = Random.Range(48, 110);
				bool flag = num > 57;
				if (flag)
				{
					num += 7;
				}
				bool flag2 = num > 90;
				if (flag2)
				{
					num += 6;
				}
				array[i] = (byte)num;
			}
			return array;
		}

		// Token: 0x0400001E RID: 30
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x0400001F RID: 31
		[NonSerialized]
		internal DownloadHandler m_DownloadHandler;

		// Token: 0x04000020 RID: 32
		[NonSerialized]
		internal UploadHandler m_UploadHandler;

		// Token: 0x04000021 RID: 33
		[NonSerialized]
		internal CertificateHandler m_CertificateHandler;

		// Token: 0x04000022 RID: 34
		[NonSerialized]
		internal Uri m_Uri;

		// Token: 0x04000023 RID: 35
		public const string kHttpVerbGET = "GET";

		// Token: 0x04000024 RID: 36
		public const string kHttpVerbHEAD = "HEAD";

		// Token: 0x04000025 RID: 37
		public const string kHttpVerbPOST = "POST";

		// Token: 0x04000026 RID: 38
		public const string kHttpVerbPUT = "PUT";

		// Token: 0x04000027 RID: 39
		public const string kHttpVerbCREATE = "CREATE";

		// Token: 0x04000028 RID: 40
		public const string kHttpVerbDELETE = "DELETE";

		// Token: 0x0200000E RID: 14
		internal enum UnityWebRequestMethod
		{
			// Token: 0x0400002D RID: 45
			Get,
			// Token: 0x0400002E RID: 46
			Post,
			// Token: 0x0400002F RID: 47
			Put,
			// Token: 0x04000030 RID: 48
			Head,
			// Token: 0x04000031 RID: 49
			Custom
		}

		// Token: 0x0200000F RID: 15
		internal enum UnityWebRequestError
		{
			// Token: 0x04000033 RID: 51
			OK,
			// Token: 0x04000034 RID: 52
			OKCached,
			// Token: 0x04000035 RID: 53
			Unknown,
			// Token: 0x04000036 RID: 54
			SDKError,
			// Token: 0x04000037 RID: 55
			UnsupportedProtocol,
			// Token: 0x04000038 RID: 56
			MalformattedUrl,
			// Token: 0x04000039 RID: 57
			CannotResolveProxy,
			// Token: 0x0400003A RID: 58
			CannotResolveHost,
			// Token: 0x0400003B RID: 59
			CannotConnectToHost,
			// Token: 0x0400003C RID: 60
			AccessDenied,
			// Token: 0x0400003D RID: 61
			GenericHttpError,
			// Token: 0x0400003E RID: 62
			WriteError,
			// Token: 0x0400003F RID: 63
			ReadError,
			// Token: 0x04000040 RID: 64
			OutOfMemory,
			// Token: 0x04000041 RID: 65
			Timeout,
			// Token: 0x04000042 RID: 66
			HTTPPostError,
			// Token: 0x04000043 RID: 67
			SSLCannotConnect,
			// Token: 0x04000044 RID: 68
			Aborted,
			// Token: 0x04000045 RID: 69
			TooManyRedirects,
			// Token: 0x04000046 RID: 70
			ReceivedNoData,
			// Token: 0x04000047 RID: 71
			SSLNotSupported,
			// Token: 0x04000048 RID: 72
			FailedToSendData,
			// Token: 0x04000049 RID: 73
			FailedToReceiveData,
			// Token: 0x0400004A RID: 74
			SSLCertificateError,
			// Token: 0x0400004B RID: 75
			SSLCipherNotAvailable,
			// Token: 0x0400004C RID: 76
			SSLCACertError,
			// Token: 0x0400004D RID: 77
			UnrecognizedContentEncoding,
			// Token: 0x0400004E RID: 78
			LoginFailed,
			// Token: 0x0400004F RID: 79
			SSLShutdownFailed,
			// Token: 0x04000050 RID: 80
			RedirectLimitInvalid,
			// Token: 0x04000051 RID: 81
			InvalidRedirect,
			// Token: 0x04000052 RID: 82
			CannotModifyRequest,
			// Token: 0x04000053 RID: 83
			HeaderNameContainsInvalidCharacters,
			// Token: 0x04000054 RID: 84
			HeaderValueContainsInvalidCharacters,
			// Token: 0x04000055 RID: 85
			CannotOverrideSystemHeaders,
			// Token: 0x04000056 RID: 86
			AlreadySent,
			// Token: 0x04000057 RID: 87
			InvalidMethod,
			// Token: 0x04000058 RID: 88
			NotImplemented,
			// Token: 0x04000059 RID: 89
			NoInternetConnection,
			// Token: 0x0400005A RID: 90
			DataProcessingError,
			// Token: 0x0400005B RID: 91
			InsecureConnectionNotAllowed
		}

		// Token: 0x02000010 RID: 16
		public enum Result
		{
			// Token: 0x0400005D RID: 93
			InProgress,
			// Token: 0x0400005E RID: 94
			Success,
			// Token: 0x0400005F RID: 95
			ConnectionError,
			// Token: 0x04000060 RID: 96
			ProtocolError,
			// Token: 0x04000061 RID: 97
			DataProcessingError
		}
	}
}
