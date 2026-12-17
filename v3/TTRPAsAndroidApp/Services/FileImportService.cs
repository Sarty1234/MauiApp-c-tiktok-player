using Android.Content;
using Android.Provider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTRPAsAndroidApp.Services
{
    public class FileImportService
    {
        public const int PickDBFileRequestCode = 1001;
        public string Status { get; private set; } = string.Empty;


        public void LaunchFilePicker(Activity activity)
        {
            var intent = new Intent(Intent.ActionOpenDocument);
            intent.AddCategory(Intent.CategoryOpenable);
            intent.SetType("*/*");

            activity.StartActivityForResult(intent, PickDBFileRequestCode);
        }


        public Stream? OpenDatabaseStream(Activity activity, Android.Net.Uri? uri)
        {
            if (uri is null)
            {
                Status = "No file picked.";
                return null;
            }

            string? displayName = GetDisplayName(activity, uri);
            if (string.IsNullOrEmpty(displayName) ||
                !displayName.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
            {
                Status = "Picked file with wrong format. Please select a .db file.";
                return null;
            }

            try
            {
                Stream? inputStream = activity.ContentResolver?.OpenInputStream(uri);
                if (inputStream is null)
                {
                    Status = "Unable to open selected file.";
                    return null;
                }

                Status = $"Selected file: {displayName}";
                return inputStream;
            }
            catch (Exception ex)
            {
                Status = $"Failed to open file: {ex.Message}";
                return null;
            }
        }


        private static string? GetDisplayName(Context context, Android.Net.Uri uri)
        {
            if (uri.Scheme == ContentResolver.SchemeContent)
            {
                using var cursor = context.ContentResolver?.Query(uri, null, null, null, null);
                if (cursor is not null && cursor.MoveToFirst())
                {
                    int nameIndex = cursor.GetColumnIndex(IOpenableColumns.DisplayName);
                    if (nameIndex >= 0)
                        return cursor.GetString(nameIndex);
                }
            }

            return Path.GetFileName(uri.Path);
        }
    }
}
