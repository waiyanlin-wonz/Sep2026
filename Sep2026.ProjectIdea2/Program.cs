// See https://aka.ms/new-console-template for more information
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

Console.WriteLine("Hello, World!");

HttpClient client = new HttpClient();
HttpResponseMessage responseGet = await client.GetAsync("https://burma-project-ideas.vercel.app/zodiac");
HttpResponseMessage responseGetById = await client.GetAsync("https://burma-project-ideas.vercel.app/zodiac/1");

if (responseGet.IsSuccessStatusCode)
{
    string jsonStr = await responseGet.Content.ReadAsStringAsync();
    Console.WriteLine(jsonStr);
}

if (responseGetById.IsSuccessStatusCode)
{
    string jsonStr = await responseGetById.Content.ReadAsStringAsync();
    Console.WriteLine(jsonStr);
}

//ZodiacCreateModel zodiacRequest = new ZodiacCreateModel
//{


//    Name = "Gemini",
//    MyanmarMonth = "နယုန်",
//    ZodiacSignImageUrl = "https://burma-project-ideas.vercel.app/images/aries.png",
//    ZodiacSign2ImageUrl = "https://burma-project-ideas.vercel.app/images/aries2.png",
//    Dates = "May 21 - June 20",
//    Element = "Air",
//    ElementImageUrl = "https://burma-project-ideas.vercel.app/images/fire.png",
//    LifePurpose = "ကိုယ့်ရဲ့အတိတ်ဘဝဟာ အတွေ့အကြုံပေါင်းများစွာကို ရှာဖွေစူးစမ်းရင်း ဖြတ်သန်းခဲ့ရတဲ့ဘဝမျိုးဖြစ်ပါတယ်",
//    Loyal = "Yes",
//    RepresentativeFlower = "Lavender",
//    Angry = "Gemini တွေဟာ ပျင်းရိငြီးငွေ့စရာကောင်းတဲ့ အခြေအနေတွေကို အလွန်မနှစ်သက်ကြပါဘူး … တစ်ခုခုကို စိတ်ဝင်စားနေချိန်မှာ အဲဒီအကြောင်းကို အဆက်မပြတ်ပြောဆိုချင်ကြပေမဲ့ သူတို့စကားကို ဖြတ်ပြောတာ၊ နားမထောင်ပေးတာမျိုးတွေ ကြုံလာရင် စိတ်တိုတတ်ကြပါတယ်..သူတို့ရဲ့ အတွေးအမြင်တွေကို နားမလည်ဘဲ တစ်ဖက်သတ်ဆုံးဖြတ်တာမျိုးကိုလည်း မကြိုက်ကြပါဘူး..အထူးသဖြင့် လွတ်လပ်စွာတွေးခေါ်ခွင့်နဲ့ ရွေးချယ်ခွင့်ကို ကန့်သတ်ခံရတာဟာ သူတို့အတွက် စိတ်အနှောင့်အယှက်အဖြစ်ဆုံးအရာတွေထဲက တစ်ခုပါ 😂",
//    Character = "",
//    PrettyFeatures = "Bright eyes and a warm smile.",
//    Traits = new Trait[]
//    {
//        new Trait { name = "Courageous", percentage = 90 },
//        new Trait { name = "Determined", percentage = 85 },
//        new Trait { name = "Confident", percentage = 80 }
//    }
//};
//string jsonCreateRequest = JsonSerializer.Serialize(zodiacRequest);
//changing to jason formt, utf8 is for burmese, 
//StringContent content = new StringContent(jsonCreateRequest, System.Text.Encoding.UTF8, Application.Json);

//var responseCreate = await client.PostAsync("https://burma-project-ideas.vercel.app/zodiac", content);
// Check status code
//Console.WriteLine($"Status Code: {responseCreate.StatusCode}");

// Read response body regardless of success or failure
//string jsonStr = await responseCreate.Content.ReadAsStringAsync();

//Console.WriteLine($"Response Body: {jsonStr}");
//if (responseCreate.IsSuccessStatusCode)
//{
//    string jsonStr = await responseCreate.Content.ReadAsStringAsync();
//    Console.WriteLine(jsonStr);
//}

//Console.WriteLine("Hello World");
Console.WriteLine(".....");
Console.ReadLine();


//public class ZodiacCreateModel
//{
//    public string Name { get; set; }
//    public string MyanmarMonth { get; set; }
//    public string ZodiacSignImageUrl { get; set; }
//    public string ZodiacSign2ImageUrl { get; set; }
//    public string Dates { get; set; }
//    public string Element { get; set; }
//    public string ElementImageUrl { get; set; }
//    public string LifePurpose { get; set; }
//    public string Loyal { get; set; }
//    public string RepresentativeFlower { get; set; }
//    public string Angry { get; set; }
//    public string Character { get; set; }
//    public string PrettyFeatures { get; set; }
//    public Trait[] Traits { get; set; }
//}

//public class Trait
//{
//    public string name { get; set; }
//    public int percentage { get; set; }
//}




