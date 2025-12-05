using System.Net;
using System.Security.Cryptography;
using System.Text;

public class VnPayLibrary
{
    public SortedList<string, string> RequestData = new SortedList<string, string>();

    public void AddRequestData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            RequestData.Add(key, value);
        }
    }

    public string CreateRequestUrl(string baseUrl, string vnpHashSecret)
    {
        var query = new List<string>();

        foreach (var kv in RequestData)
        {
            query.Add($"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}");
        }

        string rawData = string.Join("&", query);
        string secureHash = HmacSHA512(vnpHashSecret, rawData);

        return $"{baseUrl}?{rawData}&vnp_SecureHash={secureHash}";
    }

    public static string HmacSHA512(string key, string inputData)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);

        using (var hmac = new HMACSHA512(keyBytes))
        {
            byte[] hashBytes = hmac.ComputeHash(inputBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
}
