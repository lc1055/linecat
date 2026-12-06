namespace LineCat.Utility.Conf;

public class PathUtil
{
    public static string DllPath
    {
        get
        {
            return new Uri(System.Reflection.Assembly.GetExecutingAssembly().Location).LocalPath;
        }
    }

    public static string DllDirectory
    {
        get
        {
            return System.IO.Path.GetDirectoryName(DllPath);
        }
    }

}
