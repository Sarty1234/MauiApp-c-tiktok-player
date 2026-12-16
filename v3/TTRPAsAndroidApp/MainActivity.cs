using Android.Content;
using Android.Views;
using Android.Webkit;


namespace TTRPAsAndroidApp
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);


            Button? LoadNextVideoButton = FindViewById<Button>(Resource.Id.LoadNextVideoButton);
            if (LoadNextVideoButton is not null)
            {
                LoadNextVideoButton.Click += (_, _) =>
                {
                    var uri = Android.Net.Uri.Parse("https://www.tiktok.com/share/video/7712590889549352231/");
                    var intent = new Intent(Intent.ActionView, uri);
                    intent.AddFlags(ActivityFlags.NewTask);
                    StartActivity(intent);
                };
            }
        }
    }
}