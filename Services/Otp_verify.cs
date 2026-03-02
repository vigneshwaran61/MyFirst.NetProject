using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

public class VerifyOtp
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    public async Task<String> Verifier(String OTPid,String OTP)
    {
        string apiKey = "PCWVK-R9ARS-VGYKC-SR3DW";
        string id = OTPid;   // ID returned from otp/send
        string otp = OTP;    // OTP entered by user

        string requestUrl = $"https://ws.postcoder.com/pcw/{apiKey}/otp/verify";

        var formContent = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("id", id),
            new KeyValuePair<string, string>("otp", otp)
        });

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, formContent);
            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Request failed: {response.StatusCode}");
                Console.WriteLine(responseBody);
                return Convert.ToString(response.StatusCode);
            }

            using var jsonDoc = JsonDocument.Parse(responseBody);

            if (jsonDoc.RootElement.TryGetProperty("valid", out JsonElement validElement))
            {
                bool isValid = validElement.GetBoolean();
                Console.WriteLine($"OTP Valid: {isValid}");
                return Convert.ToString(isValid);
            }
            else
            {
                Console.WriteLine("Valid field not found in response.");
                return "Internal error";
            }
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Request timed out.");
            return "request timed out";
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"HTTP error: {ex.Message}");
            return ex.Message;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON parse error: {ex.Message}");
            return ex.Message;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return ex.Message;
        }
    }
}
