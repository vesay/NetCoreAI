// kodlar çalışıyor fakat gemini ücretsiz planın api keyi kısıtlı olduğu için resim üretemedi onun haricinde kodlarda bir hata bulunmamakta

using Newtonsoft.Json;
using System.Net.Http;   // StringContent sınıfı için gerekli
using System.Net.Http.Json;
using System.Text;       // Encoding sınıfı için gerekli
using System.Text.Json;
using System.Text.Json.Serialization;


class program
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            string secretsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secrets.json");

            if (!File.Exists(secretsFilePath))
            {
                Console.WriteLine("Hata: secrets.json dosyası bulunamadı! Lütfen oluşturup 'Copy to Output' ayarını yaptığından emin ol.");
                return;
            }

            string jsonString = File.ReadAllText(secretsFilePath);

            // 1. API Anahtarınız
            string apiKey = "";
            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                apiKey = doc.RootElement.GetProperty("GeminiApiKey").GetString();
            }

            // SEÇİLEN MODEL: Listede bulduğumuz "gemini-2.0-flash-exp"
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-image:generateContent?key={apiKey}";

            Console.WriteLine("Resim üretiliyor, lütfen bekleyin...");

            using (HttpClient client = new HttpClient())
            {
                // 2. İstek Gövdesi (Prompt)
                var requestBody = new
                {
                    contents = new[]
                    {
                    new
                    {
                        parts = new[]
                        {
                            // Buraya ne çizdirmek istediğinizi yazın
                            new { text = "Generate a photorealistic image of a futuristic city with flying cars, sunset lighting, 8k resolution" }
                        }
                    }
                }
                };

                var content = JsonContent.Create(requestBody);

                try
                {
                    // 3. İsteği Gönder
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("HATA: " + response.StatusCode);
                        Console.WriteLine(responseString);
                        return;
                    }

                    // 4. Gelen Cevabı İşle ve Resmi Kaydet
                    using (JsonDocument doc = JsonDocument.Parse(responseString))
                    {
                        // JSON içinde resim verisini arıyoruz (Base64 formatında gelir)
                        try
                        {
                            var root = doc.RootElement;
                            var candidates = root.GetProperty("candidates");
                            var parts = candidates[0].GetProperty("content").GetProperty("parts");

                            // Gemini bazen resmi "inlineData" içinde gönderir
                            string base64Image = null;

                            foreach (var part in parts.EnumerateArray())
                            {
                                if (part.TryGetProperty("inlineData", out var inlineData))
                                {
                                    base64Image = inlineData.GetProperty("data").GetString();
                                    break;
                                }
                            }

                            if (!string.IsNullOrEmpty(base64Image))
                            {
                                // Base64 string'i byte dizisine çevir
                                byte[] imageBytes = Convert.FromBase64String(base64Image);

                                // Dosyayı kaydet
                                string fileName = "gemini_resmi.png";
                                await File.WriteAllBytesAsync(fileName, imageBytes);

                                Console.WriteLine("\n------------------------------------------------");
                                Console.WriteLine($"✅ BAŞARILI! Resim oluşturuldu: {fileName}");
                                Console.WriteLine($"Dosya yolu: {Path.GetFullPath(fileName)}");
                                Console.WriteLine("------------------------------------------------");
                            }
                            else
                            {
                                Console.WriteLine("⚠️ Model cevap verdi ama içinde resim verisi bulunamadı.");
                                Console.WriteLine("Gelen Cevap: " + responseString);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Resim verisi ayrıştırılamadı. Model sadece metin dönmüş olabilir.");
                            Console.WriteLine("Hata: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Bağlantı Hatası: " + ex.Message);
                }
            }

            Console.ReadLine();
        }

    }
}
