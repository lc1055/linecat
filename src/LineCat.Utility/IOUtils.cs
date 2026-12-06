
namespace LineCat.Utility;

public class IOUtils
{

    /// <summary>
    /// 文件夹是否存在
    /// </summary>
    /// <param name="directory">文件夹</param>
    /// <returns></returns>
    public static bool DirectoryExists(string directory)
    {
        return Directory.Exists(directory);
    }

    /// <summary>
    /// 创建文件夹
    /// </summary>
    /// <param name="directory"></param>
    /// <returns></returns>
    public static bool CreateDirectory(string directory)
    {
        if (Directory.Exists(directory))
        {
            return true;
        }
        try
        {
            Directory.CreateDirectory(directory);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 清空目录
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    public static bool ClearDirectory(string dir)
    {
        TryDeleteDirectory(dir);
        return CreateDirectory(dir);
    }

    /// <summary>
    /// 复制整个目录
    /// </summary>
    /// <param name="sourcePath"></param>
    /// <param name="destDir"></param>
    public static void CopyDirectory(string sourcePath, string destDir)
    {
        string floderName = Path.GetFileName(sourcePath);
        DirectoryInfo di = Directory.CreateDirectory(Path.Combine(destDir, floderName));
        string[] files = Directory.GetFileSystemEntries(sourcePath);

        foreach (string file in files)
        {
            if (Directory.Exists(file))
            {
                CopyDirectory(file, di.FullName);
            }
            else
            {
                File.Copy(file, Path.Combine(di.FullName, Path.GetFileName(file)), true);
            }
        }
    }

    /// <summary>
    /// 删除文件夹
    /// </summary>
    /// <param name="directory"></param>
    /// <param name="includeChildDir">是否包含子目录和文件</param>
    /// <returns></returns>
    public static bool TryDeleteDirectory(string directory, bool includeChildDir = true)
    {
        try
        {
            Directory.Delete(directory, includeChildDir);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取指定路径的大小
    /// </summary>
    /// <param name="dirPath">路径</param>
    /// <returns></returns>
    public static long GetDirectoryLength(string dirPath)
    {
        long len = 0;
        //判断该路径是否存在（是否为文件夹）
        if (Directory.Exists(dirPath))
        {
            //定义一个DirectoryInfo对象
            DirectoryInfo di = new DirectoryInfo(dirPath);

            //通过GetFiles方法，获取di目录中的所有文件的大小
            foreach (FileInfo fi in di.GetFiles())
            {
                len += fi.Length;
            }
            //获取di中所有的文件夹，并存到一个新的对象数组中，以进行递归
            DirectoryInfo[] dis = di.GetDirectories();
            if (dis.Length > 0)
            {
                for (int i = 0; i < dis.Length; i++)
                {
                    len += GetDirectoryLength(dis[i].FullName);
                }
            }
        }
        else
        {
            //查询文件的大小
            var fileInfo = new FileInfo(dirPath);
            if (fileInfo.Exists)
            {
                len = fileInfo.Length;
            }
        }
        return len;
    }

    /// <summary>
    /// 获取文件列表
    /// </summary>
    /// <param name="filePath">文件夹物理路径</param>
    /// <param name="searchPattern">文件名条件</param>
    /// <returns></returns>
    public static string[] GetFilesFromDirectory(string filePath, string searchPattern)
    {
        if (DirectoryExists(filePath))
        {
            return Directory.GetFiles(filePath, searchPattern);
        }
        else
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// 获取一级子文件夹列表
    /// </summary>
    /// <param name="parentDirPath">父文件夹物理路径</param>
    /// <param name="searchPattern">文件夹名称条件</param>
    /// <returns></returns>
    public static string[] GetDirectoriesFromDirectory(string parentDirPath, string searchPattern)
    {
        if (DirectoryExists(parentDirPath))
        {
            return Directory.GetDirectories(parentDirPath, searchPattern, SearchOption.TopDirectoryOnly);
        }
        else
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// 文件是否存在
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns></returns>
    public static bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }

    /// <summary>
    /// 二进制写入文件
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="targetPath"></param>
    /// <returns></returns>
    public static async Task SaveFileByte(byte[] buffer, string targetPath)
    {
        using (var fs = new FileStream(targetPath, FileMode.OpenOrCreate))
        {
            await fs.WriteAsync(buffer, 0, buffer.Length);
        }
    }

    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns></returns>
    public static void TryDeleteFile(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch { }
    }

    /// <summary>
    /// 计算文件大小函数(保留两位小数),Size为字节大小
    /// </summary>
    /// <param name="Size">初始文件大小</param>
    /// <returns></returns>
    public static string CountSize(long Size)
    {
        string m_strSize = "";
        long FactSize = 0;
        FactSize = Size;
        if (FactSize < 1024.00)
            m_strSize = FactSize.ToString("F2") + " Byte";
        else if (FactSize >= 1024.00 && FactSize < 1048576)
            m_strSize = (FactSize / 1024.00).ToString("F2") + " K";
        else if (FactSize >= 1048576 && FactSize < 1073741824)
            m_strSize = (FactSize / 1024.00 / 1024.00).ToString("F2") + " M";
        else if (FactSize >= 1073741824)
            m_strSize = (FactSize / 1024.00 / 1024.00 / 1024.00).ToString("F2") + " G";
        return m_strSize;
    }

    /// <summary>
    /// 格式化文件大小的C#方法
    /// </summary>
    /// <param name="filesize">文件的大小,传入的是一个bytes为单位的参数</param>
    /// <returns>格式化后的值</returns>
    public static string GetFileSize(long filesize)
    {
        if (filesize < 0)
        {
            return "0";
        }
        else if (filesize >= 1024 * 1024 * 1024) //文件大小大于或等于1024MB
        {
            return string.Format("{0:0.00} GB", (double)filesize / (1024 * 1024 * 1024));
        }
        else if (filesize >= 1024 * 1024) //文件大小大于或等于1024KB
        {
            return string.Format("{0:0.00} MB", (double)filesize / (1024 * 1024));
        }
        else if (filesize >= 1024) //文件大小大于等于1024bytes
        {
            return string.Format("{0:0.00} KB", (double)filesize / 1024);
        }
        else
        {
            return string.Format("{0:0.00} bytes", filesize);
        }
    }

    /// <summary>
    /// 过滤文件名中不合规字符
    /// </summary>
    /// <returns></returns>
    public static string FilterFileName(string str)
    {
        return str.Replace(@"/", "／").Replace(@"\", "＼").Replace(@":", "：").Replace(@"?", "？").Replace(@"*", "＊").Replace(@"<", "〈").Replace(@">", "〉").Replace("\"", "“").Replace(@"|", "｜").Replace("'", "＇");
    }

}

