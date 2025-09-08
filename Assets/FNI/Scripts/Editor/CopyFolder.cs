using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

public class CopyFolder : IS_EditorWindow<CopyFolder>
{
    private static string input;
    public static string path_original = "";
    public static string path_dest = "";

	[MenuItem("IS/Copy Folder")]
	static void Open()
	{
		if (InitWindow("Copy Folder"))
			SetWindowSize(new Vector2(650, 200), new Vector2(650, 200));
	}


	void OnGUI()
    {
		if (GUILayout.Button("원본: " + path_original))
		{
			path_original = EditorUtility.OpenFolderPanel("Origin Folder", path_original, "ok");
		}

		if (GUILayout.Button("위치: "+ path_dest))
		{
			path_dest = EditorUtility.SaveFolderPanel("Target Folder", path_dest, "ok");
		}

		if (path_original == "" || path_dest == "") return;

		string[] directoryNames = Directory.GetDirectories(path_dest);

		EditorGUILayout.TextArea(string.Join("\n", directoryNames));

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("확인"))
        {
			EditorUtility.DisplayProgressBar("복사", "파일을 복사 중입니다.", 0);

			for (int cnt = 0; cnt < directoryNames.Length; cnt++)
			{
				EditorUtility.DisplayProgressBar("복사", directoryNames.Length + "개 중 " + cnt + "개 파일을 복사 중입니다", (float)cnt / (float)directoryNames.Length);

				string dest = directoryNames[cnt];
				Directory.Delete(dest, true);

				CopyDirectory(path_original, dest, true);

                string originFolder = Directory.GetDirectories(dest)[0];
                string originFile   = Directory.GetFiles(dest)[0];

                DirectoryInfo directory = new DirectoryInfo(dest);
                string destFolder = Path.Combine(dest, string.Format("{0}_Data",  directory.Name));
                string destFile   = Path.Combine(dest, string.Format("{0}.exe",  directory.Name));

				if (originFolder != destFolder)
				{
					Directory.Move(originFolder, destFolder);

					File.Move(originFile, destFile);
				}
            }
			Process.Start(path_dest);
			EditorUtility.ClearProgressBar();
		}
        EditorGUILayout.Space();
        if (GUILayout.Button("취소"))
        {
			Close();
        }
        EditorGUILayout.EndHorizontal();
	}

	static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
	{
		// Get information about the source directory
		var dir = new DirectoryInfo(sourceDir);

		// Check if the source directory exists
		if (!dir.Exists)
			throw new DirectoryNotFoundException(string.Format("Source directory not found: {0}", dir.FullName));

		// Cache directories before we start copying
		DirectoryInfo[] dirs = dir.GetDirectories();

		// Create the destination directory
		Directory.CreateDirectory(destinationDir);

		// Get the files in the source directory and copy to the destination directory
		foreach (FileInfo file in dir.GetFiles())
		{
			string targetFilePath = Path.Combine(destinationDir, file.Name);
			file.CopyTo(targetFilePath);
		}

		// If recursive and copying subdirectories, recursively call this method
		if (recursive)
		{
			foreach (DirectoryInfo subDir in dirs)
			{
				string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
				CopyDirectory(subDir.FullName, newDestinationDir, true);
			}
		}
	}
}
public class IS_EditorWindow<T> : EditorWindow where T : EditorWindow
{
	public static Vector2 WindowSize { get { return curWindow == null ? new Vector2() : curWindow.position.size; } }
	public static float DefSpacingBetweenField { get { return 3; } }
	public static float Margin = 4;

	protected static T curWindow;

	protected GUIStyle TextArea_WarpMode
	{
		get
		{
			return new GUIStyle(EditorStyles.textArea)
			{
				wordWrap = true
			};
		}
	}

	protected static bool InitWindow(string title)
	{
		bool finded = FindWindow();

		curWindow.titleContent = new GUIContent() { text = title };
		curWindow.Show();

		return finded;
	}

	protected static void SetWindowSize(Vector2 size, Vector2 min = new Vector2(), Vector2 max = new Vector2())
	{
		if (curWindow == null) return;

		float posX = (Screen.currentResolution.width - size.x) / 2;
		float posY = (Screen.currentResolution.height - size.y) / 2;

		curWindow.position = new Rect(posX, posY, size.x, size.y);

		if (min != Vector2.zero)
			curWindow.minSize = min;
		if (max != Vector2.zero)
			curWindow.maxSize = max;
	}

	protected static bool FindWindow()
	{
		if (curWindow == null)
		{
			curWindow = GetWindow(typeof(T), true) as T;
			return true;
		}
		return false;
	}

	private void OnDestroy()
	{
		curWindow = null;
	}
}