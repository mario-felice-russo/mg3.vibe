namespace mg3.vibe.WinUI;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();

		builder
			.UseSharedMauiApp()
			.ConfigureMauiApp();

		return builder.Build();
	}
}
