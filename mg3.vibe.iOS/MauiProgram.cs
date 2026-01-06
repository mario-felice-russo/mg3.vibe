namespace mg3.vibe.iOS;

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
