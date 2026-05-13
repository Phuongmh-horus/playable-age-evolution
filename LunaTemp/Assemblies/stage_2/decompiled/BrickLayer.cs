using System.Collections.Generic;
using GamePlay.Entities;

public class BrickLayer : PoolEntity
{
	public int layerIndex;

	public float radius;

	public List<CapacityBrick> bricks = new List<CapacityBrick>();

	public bool isActivated = false;

	public bool isCached = false;

	private void OnEnable()
	{
		if (!isCached)
		{
			return;
		}
		foreach (CapacityBrick brick in bricks)
		{
			if (!(brick == null) && !brick.isActiveAndEnabled)
			{
				brick.gameObject.SetActive(true);
			}
		}
		isCached = false;
	}

	public void ResetLayer()
	{
		foreach (CapacityBrick brick in bricks)
		{
			if (!(brick == null))
			{
				if (brick.brickFallMotion != null)
				{
					brick.brickFallMotion.ResetBrick();
				}
				brick.isActivated = false;
				if (!brick.gameObject.activeSelf)
				{
					brick.gameObject.SetActive(true);
				}
			}
		}
	}
}
