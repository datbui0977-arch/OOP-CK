namespace BankQueueSimulation.Persistence;

/// <summary>
/// Mọi đường dẫn tính tương đối so với thư mục chứa file thực thi, nên chép cả thư mục dist/ sang máy khác vẫn chạy.
/// </summary>
public sealed class AppPaths
{
    public AppPaths() : this(AppContext.BaseDirectory)
    {
    }

    public AppPaths(string baseDirectory)
    {
        if (string.IsNullOrWhiteSpace(baseDirectory))
        {
            throw new ArgumentException("Thư mục gốc không được rỗng", nameof(baseDirectory));
        }
        BaseDirectory = Path.GetFullPath(baseDirectory);
    }

    public string BaseDirectory { get; }

    /// <summary>Thư mục kịch bản, tương đối: config/scenarios.</summary>
    public string ScenariosDirectory => Resolve(Path.Combine("config", "scenarios"));

    /// <summary>Đổi đường dẫn tương đối thành tuyệt đối dưới thư mục gốc; từ chối đường dẫn thoát ra ngoài.</summary>
    public string Resolve(string relativePath)
    {
        if (Path.IsPathRooted(relativePath))
        {
            throw new ArgumentException("Chỉ nhận đường dẫn tương đối", nameof(relativePath));
        }
        string full = Path.GetFullPath(Path.Combine(BaseDirectory, relativePath));
        string root = BaseDirectory.EndsWith(Path.DirectorySeparatorChar)
            ? BaseDirectory
            : BaseDirectory + Path.DirectorySeparatorChar;
        if (!full.StartsWith(root, StringComparison.Ordinal) && full != BaseDirectory)
        {
            throw new ArgumentException("Đường dẫn ra ngoài thư mục chương trình", nameof(relativePath));
        }
        return full;
    }

    /// <summary>Đường dẫn tuyệt đối → tương đối so với thư mục gốc (để hiển thị).</summary>
    public string ToRelative(string fullPath) => Path.GetRelativePath(BaseDirectory, fullPath);
}
