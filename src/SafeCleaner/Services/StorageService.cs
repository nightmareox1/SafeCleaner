using SafeCleaner.Models;

namespace SafeCleaner.Services;

public interface IStorageService
{
    List<StorageInfo> GetAllDriveInfo();
    StorageInfo GetPrimaryDriveInfo();
}

public class StorageService : IStorageService
{
    public List<StorageInfo> GetAllDriveInfo()
    {
        var drives = new List<StorageInfo>();

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (drive.DriveType != DriveType.Fixed || !drive.IsReady)
                continue;

            drives.Add(new StorageInfo
            {
                DriveName = drive.Name,
                DriveLabel = string.IsNullOrEmpty(drive.VolumeLabel) ? drive.Name : $"{drive.VolumeLabel} ({drive.Name.TrimEnd('\\')})",
                TotalBytes = drive.TotalSize,
                FreeBytes = drive.AvailableFreeSpace,
                UsedBytes = drive.TotalSize - drive.AvailableFreeSpace
            });
        }

        return drives;
    }

    public StorageInfo GetPrimaryDriveInfo()
    {
        var systemDrive = Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\";
        var driveInfo = new DriveInfo(systemDrive);

        return new StorageInfo
        {
            DriveName = driveInfo.Name,
            DriveLabel = string.IsNullOrEmpty(driveInfo.VolumeLabel) ? driveInfo.Name : $"{driveInfo.VolumeLabel} ({driveInfo.Name.TrimEnd('\\')})",
            TotalBytes = driveInfo.TotalSize,
            FreeBytes = driveInfo.AvailableFreeSpace,
            UsedBytes = driveInfo.TotalSize - driveInfo.AvailableFreeSpace
        };
    }
}
