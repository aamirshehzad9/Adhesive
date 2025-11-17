#if ANDROID
using Android.App;
using Android.Content.PM;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.Platforms.Android;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : global::Microsoft.Maui.Controls.Hosting.MauiAppCompatActivity
{
}
#endif
