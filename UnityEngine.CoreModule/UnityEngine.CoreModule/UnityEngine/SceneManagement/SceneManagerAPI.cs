using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020001A6 RID: 422
	public class SceneManagerAPI
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00013C64 File Offset: 0x00011E64
		internal static SceneManagerAPI ActiveAPI
		{
			get
			{
				return SceneManagerAPI.overrideAPI ?? SceneManagerAPI.s_DefaultAPI;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00013C74 File Offset: 0x00011E74
		public static SceneManagerAPI overrideAPI { get; }

		// Token: 0x0600086F RID: 2159 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		protected internal SceneManagerAPI()
		{
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00013C7B File Offset: 0x00011E7B
		protected internal virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return SceneManagerAPIInternal.LoadSceneAsyncNameIndexInternal(sceneName, sceneBuildIndex, parameters, mustCompleteNextFrame);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00013C87 File Offset: 0x00011E87
		protected internal virtual AsyncOperation LoadFirstScene(bool mustLoadAsync)
		{
			return null;
		}

		// Token: 0x040005D9 RID: 1497
		private static SceneManagerAPI s_DefaultAPI = new SceneManagerAPI();
	}
}
