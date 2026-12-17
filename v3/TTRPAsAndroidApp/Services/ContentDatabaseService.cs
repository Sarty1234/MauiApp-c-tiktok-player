using Microsoft.Data.Sqlite;

namespace TTRPAsAndroidApp.Services
{
    public class ContentDatabaseService
    {
        private readonly string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Personal),
            "content.db");
        public string Status { get; private set; } = string.Empty;
        public string? ActiveVideoURL { get; private set; }
        private string ConnectionString => new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWrite,
            Cache = SqliteCacheMode.Shared
        }.ConnectionString;

        private async Task<bool> VerifyContentFileAsync(CancellationToken cancellationToken = default)
        {
            MakeDatabaseDirrectory();
            if (!File.Exists(dbPath))
            {
                Status = "No content file detected.";
                return false;
            }


            try
            {
                await using var connection = new SqliteConnection(ConnectionString);
                await connection.OpenAsync(cancellationToken);

                await using var commannd = connection.CreateCommand();
                commannd.CommandText = "SELECT COUNT(url) FROM record;";

                object? result = await commannd.ExecuteScalarAsync(cancellationToken);
                if (result is null or DBNull)
                {
                    Status = "Content file returned null object.";
                    return false;
                }

                long urlListLength = Convert.ToInt64(result);
                if (urlListLength <= 0)
                {
                    Status = "Content file does not have any records.";
                    return false;
                }

                return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (SqliteException ex)
            {
                Status = $"Something wrong with content file: {ex.Message}";
                return false;
            }
        }


        private void MakeDatabaseDirrectory()
        {
            string? directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }


        public async Task<string?> GetNextVideoURLAsync(CancellationToken cancellationToken = default)
        {
            MakeDatabaseDirrectory();
            if (!File.Exists(dbPath))
            {
                Status = "No content file detected.";
                return null;
            }


            try
            {
                await using var connection = new SqliteConnection(ConnectionString);
                await connection.OpenAsync(cancellationToken);

                await using var commannd = connection.CreateCommand();
                commannd.CommandText = @"
                        DELETE FROM record
                        WHERE id = (
                            SELECT id FROM record
                            ORDER BY id ASC
                            LIMIT 1
                        )
                        RETURNING url;
                    ";

                await using var reader = await commannd.ExecuteReaderAsync(cancellationToken);
                if (!await reader.ReadAsync(cancellationToken))
                {
                    Status = "No more records in content file.";
                    return null;
                }

                return reader.IsDBNull(0) ? null : reader.GetString(0);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (SqliteException ex)
            {
                Status = $"Something wrong with content file: {ex.Message}";
                return null;
            }
        }


        public async Task<bool> ReplaceDataBaseAsync(
            Stream sourceStream,
            CancellationToken cancellationToken = default)
        {
            try
            {
                Status = "Loading data...";
                SqliteConnection.ClearAllPools();

                MakeDatabaseDirrectory();
                await using var fileStream = new FileStream(
                    dbPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None);

                await sourceStream.CopyToAsync(fileStream, cancellationToken);
                await fileStream.FlushAsync(cancellationToken);

                Status = "Veryfying data...";
                return await VerifyContentFileAsync(cancellationToken);
            } catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            } catch (Exception ex)
            {
                Status = $"Failed to replace database: {ex.Message}";
                return false;
            }
        }


        public void DeleteContentFile()
        {
            MakeDatabaseDirrectory();
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }

            Status = "Deleted content file.";
        }
    }
}
