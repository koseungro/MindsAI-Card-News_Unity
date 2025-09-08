using UnityEngine;
using Medimind;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
#endif

/// <summary>
/// 빌드 전 후로 이벤트를 발생 시킵니다.
/// </summary>
public class BuildOption : MonoBehaviour
#if UNITY_EDITOR
	, IPreprocessBuild, IPostprocessBuild
{
	public int callbackOrder { get { return 0; } }

	/// <summary>
	/// 빌드 전 호출 되는 함수
	/// </summary>
	/// <param name="target"></param>
	/// <param name="path"></param>
	public void OnPreprocessBuild(BuildTarget target, string path)
	{
		OnPreprocessBuild(path);
	}
	/// <summary>
	/// 빌드 후 호출 되는 함수
	/// </summary>
	/// <param name="target"></param>
	/// <param name="path"></param>
	public void OnPostprocessBuild(BuildTarget target, string path)
	{
		OnPostprocessBuild(path);
	}
#else
{
#endif
	public virtual void OnPreprocessBuild(string path) { }
	public virtual void OnPostprocessBuild(string path) { }
}
