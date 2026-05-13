using UnityEngine;

[DisallowMultipleComponent]
public class GamePlayTutElement : MonoBehaviour
{
	[SerializeField]
	private bool isShowTut = true;

	public bool IsShowTut
	{
		get
		{
			return isShowTut;
		}
		set
		{
			isShowTut = value;
		}
	}

	public void Initialize()
	{
		ApplyVisibility();
	}

	public void ApplyVisibility()
	{
		base.gameObject.SetActive(isShowTut);
	}
}
