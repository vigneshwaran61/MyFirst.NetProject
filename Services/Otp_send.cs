using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Mail;

public class SentOtp
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

      public async Task<String> Sender(String num)
    {
        string apiKey = "PCWVK-R9ARS-VGYKC-SR3DW";
        string to = num;
        string from = "CREW-32";
        string message = @"Hello, A Warm Welcome from [from]. Your security code is [otp]. It will expire in [expiry] minutes. Do not share this code";
        int otpLength = 5;
        int expiry = 10;


        string requestUrl = $"https://ws.postcoder.com/pcw/{apiKey}/otp/send";

        var formContent = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("to", to),
            new KeyValuePair<string, string>("from", from),
            new KeyValuePair<string, string>("message", message),
            new KeyValuePair<string, string>("otplength", otpLength.ToString()),
            new KeyValuePair<string, string>("expiry", expiry.ToString())
        });

        try
        {
            HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, formContent);
            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Request failed: {response.StatusCode}");
                Console.WriteLine(responseBody);
                return "request failed"+ response.StatusCode;
            }

            using var jsonDoc = JsonDocument.Parse(responseBody);

            if (jsonDoc.RootElement.TryGetProperty("id", out JsonElement idElement))
            {
                Console.WriteLine($"OTP ID: {idElement.GetString()}");
                return idElement.GetString();
            }
            else
            {
                Console.WriteLine("ID not found in response.");
                return "Id not found";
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
        return "";
    }
}