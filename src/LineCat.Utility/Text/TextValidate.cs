using System.Text.RegularExpressions;

namespace LineCat.Utility;

public class TextValidate
{
    private static Regex RegInteger = new Regex("^[0-9]+$");
    private static Regex RegNumber = new Regex("^\\d+$");
    private static Regex RegNumberSign = new Regex("^[+-]?\\d+$");
    private static Regex RegIntegerSign = new Regex("^[+-]?[0-9]+$");
    private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]*$");
    private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]*$"); //等价于^[+-]?\d+[.]?\d+$
    private static Regex RegEmail = new Regex("^\\w+([-+.]\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$");//w 英文字母或数字的字符串，和 [a-zA-Z0-9] 语法一样 
    private static Regex RegChinese = new Regex("[\u4e00-\u9fa5]");
    private static Regex RegPhone = new Regex("^((\\(\\d{2,3}\\))|(\\d{3}\\-))?(\\(0\\d{2,3}\\)|0\\d{2,3}-)?[1-9]\\d{6,7}(\\-\\d{1,4})?$");
    private static Regex RegURL = new Regex("^http:\\/\\/[A-Za-z0-9]+\\.[A-Za-z0-9]+[\\/=\\?%\\-&_~`@[\\]\\':+!]*([^<>\\\"\\\"])*$");
    private static Regex RegHtml = new Regex("<\\/*[^<>]*>");
    private static Regex RegLink = new Regex("<\\/a*[^<>]*>");
    private static Regex RegGUID = new Regex(@"^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$", RegexOptions.IgnoreCase);
    private static Regex RegIP = new Regex("^(\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3})$");
    private static Regex RegMobileNo = new Regex(@"^(13|15|18|14)\d{9}$");
    //private static readonly string DigitText = "零壹贰叁肆伍陆柒捌玖";
    //private static readonly string PositionText = "圆拾佰仟萬億兆京垓秭穰";
    //private static readonly string OtherText = "分角整负";

    #region 判断文本的类型或格式
    /// <summary>
    /// 正则判断
    /// </summary>
    /// <param name="inputData"></param>
    /// <param name="strRegex"></param>
    /// <returns></returns>
    public static bool IsRegexMatch(string inputData, string strRegex)
    {
        Regex strTmp = new Regex(strRegex);
        Match match1 = strTmp.Match(inputData);
        return match1.Success;
    }

    /// <summary>
    /// 判断是否IP
    /// </summary>
    /// <param name="IP"></param>
    /// <returns></returns>
    public static bool IsIP(string IP)
    {
        if (!string.IsNullOrEmpty(IP))
        {
            Match match1 = RegIP.Match(IP);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 判断是否为数字
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsNumber(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegNumber.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否为带符号数字
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsNumberSign(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegNumberSign.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否是无符号整数
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsInteger(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegInteger.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否是 有符号整数
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsIntegerSign(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegIntegerSign.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否为无符号浮点数
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsDecimal(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegDecimal.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    //判断是否为有符号浮点数
    public static bool IsDecimalSign(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegDecimalSign.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否是电话号码
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsPhone(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegPhone.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 判断是否是手机号码
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsMobilePhone(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegMobileNo.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 判断是否含有中文
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsChineseExist(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegChinese.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否为EMAIL格式
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsEmail(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegEmail.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }

    }
    /// <summary>
    /// 判断是否是URL格式
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsUrl(string inputData)
    {
        if (inputData != null)
        {
            Match match1 = RegURL.Match(inputData);
            return match1.Success;
        }
        else
        {
            return false;
        }

    }
    /// <summary>
    /// 判断是否是日期
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsDateTime(string inputData)
    {
        try
        {
            System.DateTime tmpDate = System.DateTime.Parse(inputData);
            return true;
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否数字数组
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsIntegerArray(string inputData)
    {
        try
        {
            string[] tmpList = inputData.Split(',');
            foreach (string _str in tmpList)
            {
                if (!IsInteger(_str))
                    return false;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// 判断是否GUID
    /// </summary>
    /// <param name="inputData"></param>
    /// <returns></returns>
    public static bool IsGUID(string inputData)
    {
        try
        {
            Match m = RegGUID.Match(inputData);
            if (m.Success)
            {
                //可以转换
                return true;
            }
            else
            {
                //不可转换
                return false;
            }
        }
        catch
        {
            return false;
        }
    }
    #endregion
}
