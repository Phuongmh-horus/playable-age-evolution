public static class TextUtility
{
	public static string GetI2(string term)
	{
		switch (term)
		{
		case "ui_ingame_level":
			return "Lv";
		case "ui_ingame_capacity":
			return "Cap";
		case "ui_button_play":
			return "PLAY";
		case "ui_button_retry":
			return "RETRY";
		case "ui_button_continue":
			return "CONTINUE";
		default:
			return term;
		}
	}

	public static string ToShortNumberString(long num)
	{
		if (num < 1000)
		{
			return num.ToString();
		}
		if (num >= 1000000000000000L)
		{
			return ((double)num / 1000000000000000.0).ToString("0.#") + "a";
		}
		if (num >= 1000000000000L)
		{
			return ((double)num / 1000000000000.0).ToString("0.#") + "T";
		}
		if (num >= 1000000000)
		{
			return ((double)num / 1000000000.0).ToString("0.#") + "B";
		}
		if (num >= 1000000)
		{
			return ((double)num / 1000000.0).ToString("0.#") + "M";
		}
		return ((double)num / 1000.0).ToString("0.#") + "K";
	}
}
