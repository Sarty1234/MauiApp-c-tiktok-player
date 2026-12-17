using Android.Content;
using Android.Database.Sqlite;
using Android.Provider;
using Android.Views;
using Android.Webkit;
using Android.Widget;
using TTRPAsAndroidApp.Services;


namespace TTRPAsAndroidApp
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private readonly ContentDatabaseService _contentDatabaseService = new();
        private readonly FileImportService _fileImportService = new();


        private TextView? _statusTextView;



        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            _statusTextView = FindViewById<TextView>(Resource.Id.StatusTextView);
            SetStatus("Ready");

            Button? loadNextVideoButton = FindViewById<Button>(Resource.Id.LoadNextVideoButton);
            if (loadNextVideoButton is not null)
            {
                loadNextVideoButton.Click += async (_, _) =>
                {
                    SetStatus("Loading next video...");
                    LoadNextVideoByIntent(await _contentDatabaseService.GetNextVideoURLAsync());
                };
            }

            Button? loadContentDatabaseButton = FindViewById<Button>(Resource.Id.LoadContentDatabaseButton);
            if (loadContentDatabaseButton is not null)
            {
                loadContentDatabaseButton.Click += (_, _) =>
                {
                    SetStatus("Selecting database file...");
                    _fileImportService.LaunchFilePicker(this);
                };
            }
        }


        private void LoadNextVideoByIntent(string? id)
        {
            if (id == null)
            {
                SetStatus("Video id not loaded.");
                return;
            }


            var uri = Android.Net.Uri.Parse($"https://www.tiktok.com/share/video/{id}/");
            var intent = new Intent(Intent.ActionView, uri);
            intent.AddFlags(ActivityFlags.NewTask);
            StartActivity(intent);
        }

        protected override async void OnActivityResult(int requestCode, Result resultCode, Intent? data)
        {
            base.OnActivityResult(requestCode, resultCode, data);

            if (requestCode != FileImportService.PickDBFileRequestCode)
                return;

            if (resultCode != Result.Ok || data?.Data is null)
            {
                SetStatus("File selection cancelled.");
                return;
            }

            try
            {
                await using Stream? stream = _fileImportService.OpenDatabaseStream(this, data.Data);
                if (stream is null)
                {
                    string message = string.IsNullOrWhiteSpace(_fileImportService.Status)
                        ? "Could not open the selected file."
                        : _fileImportService.Status;

                    SetStatus(message);
                    ShowError("Import Error", message);
                    return;
                }

                SetStatus("Replacing database...");
                bool success = await _contentDatabaseService.ReplaceDataBaseAsync(stream);
                string dbStatus = success ? "Database imported successfully." : 
                    (
                        string.IsNullOrWhiteSpace(_contentDatabaseService.Status) 
                        ? "Failed to import database."
                        : _contentDatabaseService.Status
                    );

                SetStatus(dbStatus);

                if (!success)
                {
                    ShowError("Database Error", dbStatus);
                }
            }
            catch (Exception ex)
            {
                string message = $"Unexpected error: {ex.Message}";
                SetStatus(message);
                ShowError("Error", message);
            }
        }

        private void SetStatus(string message)
        {
            RunOnUiThread(() =>
            {
                if (_statusTextView is not null)
                {
                    _statusTextView.Text = message;
                }

                //Toast.MakeText(this, message, ToastLength.Short)?.Show();
            });
        }

        private void ShowError(string title, string message)
        {
            RunOnUiThread(() =>
            {
                new AlertDialog.Builder(this)!
                    .SetTitle(title)!
                    .SetMessage(message)!
                    .SetPositiveButton("OK", (_, _) => { })!
                    .Show();
            });
        }

    }
}