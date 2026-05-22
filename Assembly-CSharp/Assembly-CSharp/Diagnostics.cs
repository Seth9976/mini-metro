using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000176 RID: 374
public static class Diagnostics
{
	// Token: 0x02000177 RID: 375
	public enum ReportOrigin
	{
		// Token: 0x040009BD RID: 2493
		Local,
		// Token: 0x040009BE RID: 2494
		Remote
	}

	// Token: 0x02000178 RID: 376
	public enum ReportState
	{
		// Token: 0x040009C0 RID: 2496
		Searching,
		// Token: 0x040009C1 RID: 2497
		Downloading,
		// Token: 0x040009C2 RID: 2498
		Error,
		// Token: 0x040009C3 RID: 2499
		Ready
	}

	// Token: 0x02000179 RID: 377
	public class ReportAttachment
	{
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000621FA File Offset: 0x000603FA
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x00062202 File Offset: 0x00060402
		public string Filename { get; private set; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0006220B File Offset: 0x0006040B
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x00062213 File Offset: 0x00060413
		public string LocalFilepath { get; private set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0006221C File Offset: 0x0006041C
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x00062224 File Offset: 0x00060424
		public byte[] Data { get; private set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0006222D File Offset: 0x0006042D
		public int Size
		{
			get
			{
				if (this.Data != null)
				{
					return this.Data.Length;
				}
				if (!string.IsNullOrEmpty(this.LocalFilepath) && File.Exists(this.LocalFilepath))
				{
					return (int)new FileInfo(this.LocalFilepath).Length;
				}
				return 0;
			}
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0006226D File Offset: 0x0006046D
		public ReportAttachment(string filename, byte[] data)
		{
			this.Filename = filename;
			this.LocalFilepath = null;
			this.Data = data;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0006228A File Offset: 0x0006048A
		public ReportAttachment(string filename, string localFilepath)
		{
			this.Filename = filename;
			this.LocalFilepath = localFilepath;
			this.Data = null;
		}
	}

	// Token: 0x0200017A RID: 378
	public class ReportUpload
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x000622A7 File Offset: 0x000604A7
		public ReportUpload(Diagnostics.Report report)
		{
			this.Id = 0;
			this.IsComplete = false;
			this.BytesUploaded = 0;
			this.BytesToUpload = report.TotalAttachmentSize;
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x000622D0 File Offset: 0x000604D0
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x000622D8 File Offset: 0x000604D8
		public int Id { get; set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000622E1 File Offset: 0x000604E1
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x000622E9 File Offset: 0x000604E9
		public bool IsComplete { get; set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x000622F2 File Offset: 0x000604F2
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x000622FA File Offset: 0x000604FA
		public int BytesUploaded { get; set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x00062303 File Offset: 0x00060503
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x0006230B File Offset: 0x0006050B
		public int BytesToUpload { get; private set; }
	}

	// Token: 0x0200017B RID: 379
	public class Report
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x00062314 File Offset: 0x00060514
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x0006231C File Offset: 0x0006051C
		public int Id { get; private set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00062325 File Offset: 0x00060525
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x0006232D File Offset: 0x0006052D
		public string Motive { get; set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x00062336 File Offset: 0x00060536
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x0006233E File Offset: 0x0006053E
		public Diagnostics.ReportOrigin Origin { get; private set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x00062347 File Offset: 0x00060547
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x0006234F File Offset: 0x0006054F
		public Diagnostics.ReportState State { get; private set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x00062358 File Offset: 0x00060558
		public int TotalAttachmentSize
		{
			get
			{
				int num = 0;
				foreach (Diagnostics.ReportAttachment reportAttachment in this._attachments)
				{
					num += reportAttachment.Size;
				}
				return num;
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000623B0 File Offset: 0x000605B0
		public Report()
		{
			this.Id = -1;
			this.Origin = Diagnostics.ReportOrigin.Local;
			this.State = Diagnostics.ReportState.Ready;
			this.SetMetadata("deviceModel", SystemInfo.deviceModel, true);
			this.SetMetadata("deviceType", SystemInfo.deviceType.ToString(), false);
			if (Application.isEditor)
			{
				this.SetMetadata("deviceName", SystemInfo.deviceName, true);
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00062441 File Offset: 0x00060641
		public void SetMetadata(string key, string value, bool index = false)
		{
			this._metadata[key] = value;
			if (index)
			{
				this._metadataIndices.Add(key);
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00062460 File Offset: 0x00060660
		public void AttachFile(string filename, string localFilepath)
		{
			this._attachments.Add(new Diagnostics.ReportAttachment(filename, localFilepath));
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00062474 File Offset: 0x00060674
		public void AttachFile(string filename, byte[] data)
		{
			this._attachments.Add(new Diagnostics.ReportAttachment(filename, data));
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00062488 File Offset: 0x00060688
		public Diagnostics.ReportAttachment GetAttachment(int attachmentIndex)
		{
			return this._attachments[attachmentIndex];
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x00062496 File Offset: 0x00060696
		public IEnumerable<Diagnostics.ReportAttachment> Attachments
		{
			get
			{
				return this._attachments;
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x000624A0 File Offset: 0x000606A0
		public Diagnostics.ReportUpload Upload()
		{
			if (this.Origin != Diagnostics.ReportOrigin.Local)
			{
				return null;
			}
			Diagnostics.ReportUpload reportUpload = new Diagnostics.ReportUpload(this);
			Diagnostics.Report.GetCoroutineHost().StartCoroutine(this.DoUpload(reportUpload));
			return reportUpload;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000624D4 File Offset: 0x000606D4
		public static Diagnostics.Report Download(int id)
		{
			Diagnostics.Report report = new Diagnostics.Report(id);
			Diagnostics.Report.GetCoroutineHost().StartCoroutine(report.DoDownload());
			return report;
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x000624FC File Offset: 0x000606FC
		public static Diagnostics.Report SearchAndDownload(string metadataSearchKey, string metadataSearchValue)
		{
			Diagnostics.Report report = new Diagnostics.Report(metadataSearchKey, metadataSearchValue);
			Diagnostics.Report.GetCoroutineHost().StartCoroutine(report.DoSearch());
			return report;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x00062523 File Offset: 0x00060723
		private Report(int id)
		{
			this.Id = id;
			this.Origin = Diagnostics.ReportOrigin.Remote;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0006255A File Offset: 0x0006075A
		private Report(string metadataSearchKey, string metadataSearchValue)
		{
			this.Id = -1;
			this.Origin = Diagnostics.ReportOrigin.Remote;
			this.SetMetadata(metadataSearchKey, metadataSearchValue, false);
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0006259A File Offset: 0x0006079A
		private static MonoBehaviour GetCoroutineHost()
		{
			if (Diagnostics.Report._coroutineHost == null)
			{
				Diagnostics.Report._coroutineHost = new GameObject().AddComponent<Diagnostics.Report.CoroutineHost>();
			}
			return Diagnostics.Report._coroutineHost;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000625BD File Offset: 0x000607BD
		private IEnumerator DoUpload(Diagnostics.ReportUpload upload)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in this._metadata.Keys)
			{
				string text2 = this._metadata[text];
				if (this._metadataIndices.Contains(text))
				{
					dictionary[text + "*"] = text2;
				}
				else
				{
					dictionary[text] = text2;
				}
			}
			if (!string.IsNullOrEmpty(this.Motive))
			{
				dictionary["motive*"] = this.Motive;
			}
			global::Metro.Debug.Log("Uploading new report with metadata:");
			foreach (string text3 in dictionary.Keys)
			{
				global::Metro.Debug.Log("\t{0}: {1}", new object[]
				{
					text3,
					dictionary[text3]
				});
			}
			List<IMultipartFormSection> formSections = new List<IMultipartFormSection>();
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				formSections.Add(new MultipartFormDataSection(keyValuePair.Key, keyValuePair.Value));
			}
			UnityWebRequest www = UnityWebRequest.Post("https://api.dinopoloclub.com/1/diagnostics/report/new/", formSections);
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				global::Metro.Debug.LogWarning("Failed to upload report.", Array.Empty<object>());
				global::Metro.Debug.LogWarning("{0}", new object[] { www.error });
			}
			else
			{
				JSON.Dictionary dictionary2 = JSON.ToDictionary(JSON.LoadFromString(www.downloadHandler.text));
				if (dictionary2 == null || dictionary2.GetString("result") != "ok")
				{
					global::Metro.Debug.LogWarning("Failed to upload report, result '{0}'.", new object[] { dictionary2.GetString("result") });
				}
				else
				{
					int @int = dictionary2.GetInt("reportId", 0);
					if (@int <= 0)
					{
						global::Metro.Debug.LogWarning("Failed to upload report, invalid id {0}.", new object[] { @int });
					}
					else
					{
						upload.Id = @int;
						this.Id = @int;
						global::Metro.Debug.Log("Filed report with id {0}, uploading attachments.", new object[] { this.Id });
						foreach (Diagnostics.ReportAttachment reportAttachment in this._attachments)
						{
							string filename = reportAttachment.Filename;
							byte[] filedata = reportAttachment.Data;
							global::Metro.Debug.Log("Uploading {0} ({1} bytes).", new object[] { filename, filedata.Length });
							int attachmentBytesUploaded = 0;
							while (attachmentBytesUploaded < filedata.Length)
							{
								int num = Mathf.Min(filedata.Length - attachmentBytesUploaded, 524288);
								byte[] array = new byte[num];
								Array.Copy(filedata, attachmentBytesUploaded, array, 0, num);
								attachmentBytesUploaded += num;
								upload.BytesUploaded += num;
								formSections.Clear();
								formSections.Add(new MultipartFormFileSection(filename, array));
								global::Metro.Debug.Log("Uploading chunk of {0} bytes.", new object[] { num });
								UnityWebRequest attachmentRequest = UnityWebRequest.Post(string.Format("{0}diagnostics/report/{1}/attachment/", "https://api.dinopoloclub.com/1/", this.Id), formSections);
								yield return attachmentRequest.SendWebRequest();
								if (attachmentRequest.result != UnityWebRequest.Result.Success)
								{
									global::Metro.Debug.LogWarning("Failed to upload attachment.", Array.Empty<object>());
									global::Metro.Debug.LogWarning("{0}", new object[] { attachmentRequest.error });
									break;
								}
								global::Metro.Debug.Log("{0}", new object[] { attachmentRequest.downloadHandler.text });
								JSON.Dictionary dictionary3 = JSON.ToDictionary(JSON.LoadFromString(attachmentRequest.downloadHandler.text));
								string text4 = null;
								if (dictionary3 != null)
								{
									text4 = dictionary3.GetString("result");
								}
								if (string.IsNullOrEmpty(text4) || text4 != "ok")
								{
									global::Metro.Debug.Log("Failed to upload attachment, result '{0}'.", new object[] { text4 });
									break;
								}
								global::Metro.Debug.Log("Uploaded {0} / {1} bytes.", new object[] { attachmentBytesUploaded, filedata.Length });
								attachmentRequest = null;
							}
							filename = null;
							filedata = null;
						}
						List<Diagnostics.ReportAttachment>.Enumerator enumerator3 = default(List<Diagnostics.ReportAttachment>.Enumerator);
					}
				}
			}
			upload.IsComplete = true;
			yield break;
			yield break;
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x000625D3 File Offset: 0x000607D3
		private IEnumerator DoSearch()
		{
			this.State = Diagnostics.ReportState.Searching;
			string searchKey = null;
			string searchValue = null;
			foreach (string text in this._metadata.Keys)
			{
				searchKey = text;
				searchValue = this._metadata[searchKey];
			}
			if (searchKey == null || searchValue == null)
			{
				this.State = Diagnostics.ReportState.Error;
				yield break;
			}
			UnityWebRequest www = UnityWebRequest.Get(string.Format("{0}diagnostics/report/search/?{1}={2}", "https://api.dinopoloclub.com/1/", searchKey, searchValue));
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				global::Metro.Debug.LogWarning("Failed to search for report matching metadata {0} = {1}.", new object[] { searchKey, searchValue });
				global::Metro.Debug.LogWarning("{0}", new object[] { www.error });
				this.State = Diagnostics.ReportState.Error;
			}
			else
			{
				JSON.Dictionary dictionary = JSON.ToDictionary(JSON.LoadFromString(www.downloadHandler.text));
				if (dictionary == null || dictionary.GetString("result") != "ok")
				{
					global::Metro.Debug.LogWarning("Failed to search for report, result '{0}'.", new object[] { dictionary.GetString("result") });
					this.State = Diagnostics.ReportState.Error;
				}
				else
				{
					JSON.Array array = dictionary.GetArray("reportIds");
					if (array == null || array.Count == 0)
					{
						global::Metro.Debug.LogWarning("Failed to find a report matching metadata {0} = {1}.", new object[] { searchKey, searchValue });
						this.State = Diagnostics.ReportState.Error;
						yield break;
					}
					this.Id = Convert.ToInt32(array[0]);
					yield return Diagnostics.Report.GetCoroutineHost().StartCoroutine(this.DoDownload());
				}
				this.State = Diagnostics.ReportState.Ready;
			}
			yield break;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x000625E2 File Offset: 0x000607E2
		private IEnumerator DoDownload()
		{
			this.State = Diagnostics.ReportState.Downloading;
			UnityWebRequest www = UnityWebRequest.Get(string.Format("{0}diagnostics/report/{1}/", "https://api.dinopoloclub.com/1/", this.Id));
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				global::Metro.Debug.LogWarning("Failed to download report {0}.", new object[] { this.Id });
				global::Metro.Debug.LogWarning("{0}", new object[] { www.error });
				this.State = Diagnostics.ReportState.Error;
			}
			else
			{
				JSON.Dictionary dictionary = JSON.ToDictionary(JSON.LoadFromString(www.downloadHandler.text));
				if (dictionary == null || dictionary.GetString("result") != "ok")
				{
					global::Metro.Debug.LogWarning("Failed to download report, result '{0}'.", new object[] { dictionary.GetString("result") });
					this.State = Diagnostics.ReportState.Error;
				}
				else
				{
					this.Motive = dictionary.GetString("name");
					dictionary.GetDictionary("metadata");
					JSON.Array attachments = dictionary.GetArray("attachments");
					if (attachments != null)
					{
						int num;
						for (int attachmentIndex = 0; attachmentIndex < attachments.Count; attachmentIndex = num)
						{
							string filename = attachments.GetString(attachmentIndex);
							if (!string.IsNullOrEmpty(filename))
							{
								www = new UnityWebRequest(string.Format("{0}diagnostics/report/{1}/attachment/?filename={2}", "https://api.dinopoloclub.com/1/", this.Id, filename));
								www.method = "GET";
								string localFilepath = Path.Combine(Application.temporaryCachePath, filename);
								if (File.Exists(localFilepath))
								{
									File.Delete(localFilepath);
								}
								www.downloadHandler = new DownloadHandlerFile(localFilepath)
								{
									removeFileOnAbort = true
								};
								yield return www.SendWebRequest();
								if (www.result != UnityWebRequest.Result.Success)
								{
									global::Metro.Debug.LogWarning("Failed to download attachment '{0}'.", new object[] { filename });
									global::UnityEngine.Debug.Log(www.error);
								}
								else
								{
									global::Metro.Debug.Log("Downloaded attachment '{0}' to {1}", new object[] { filename, localFilepath });
									this.AttachFile(filename, localFilepath);
								}
								filename = null;
								localFilepath = null;
							}
							num = attachmentIndex + 1;
						}
					}
					attachments = null;
				}
				this.State = Diagnostics.ReportState.Ready;
			}
			yield break;
		}

		// Token: 0x040009CF RID: 2511
		private readonly Dictionary<string, string> _metadata = new Dictionary<string, string>();

		// Token: 0x040009D0 RID: 2512
		private readonly HashSet<string> _metadataIndices = new HashSet<string>();

		// Token: 0x040009D1 RID: 2513
		private readonly List<Diagnostics.ReportAttachment> _attachments = new List<Diagnostics.ReportAttachment>();

		// Token: 0x040009D2 RID: 2514
		private const string ApiUrl = "https://api.dinopoloclub.com/1/";

		// Token: 0x040009D3 RID: 2515
		private const int MaxUploadSize = 524288;

		// Token: 0x040009D4 RID: 2516
		private static MonoBehaviour _coroutineHost;

		// Token: 0x0200017C RID: 380
		private class CoroutineHost : MonoBehaviour
		{
		}
	}
}
