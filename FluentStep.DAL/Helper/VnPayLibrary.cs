using System.Security.Cryptography;
using System.Text;

public class VnPayLibrary
{
    private SortedList<string, string> requestData = new SortedList<string, string>();
    private SortedList<string, string> responseData = new SortedList<string, string>();

    public void AddRequestData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
            requestData.Add(key, value);
    }

    public void AddResponseData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
            responseData.Add(key, value);
    }

    public string CreateRequestUrl(string baseUrl, string vnp_HashSecret)
    {
        StringBuilder data = new StringBuilder();
        foreach (var kv in requestData)
        {
            data.Append(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value) + "&");
        }

        string queryString = data.ToString().TrimEnd('&');
        string signData = HmacSHA512(vnp_HashSecret, queryString);
        string url = $"{baseUrl}?{queryString}&vnp_SecureHash={signData}";

        return url;
    }

    public bool ValidateSignature(string secureHash, string hashSecret)
    {
        StringBuilder data = new StringBuilder();
        foreach (var kv in responseData)
        {
            if (!kv.Key.Equals("vnp_SecureHash", StringComparison.InvariantCultureIgnoreCase))
            {
                data.Append(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value) + "&");
            }
        }
        string raw = data.ToString().TrimEnd('&');
        string check = HmacSHA512(hashSecret, raw);
        return secureHash.Equals(check, StringComparison.InvariantCultureIgnoreCase);
    }

    private static string HmacSHA512(string key, string inputData)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);

        using (var hmac = new HMACSHA512(keyBytes))
        {
            return BitConverter.ToString(hmac.ComputeHash(inputBytes)).Replace("-", "").ToLower();
        }
    }
}
