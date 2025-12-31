using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace run_api_scripts
{
    public static class SendNotification
    {
        public static async void sendNotificationToAgent()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://fcm.googleapis.com/fcm/send");
            request.Headers.Add("Authorization", "Basic bWVyY2hhbnQuUFJPVlNNQUxMV09SOjQwOWY3NTM1MjMzZGExYmU2OGQxYzg4NDBjMGVhZTEw");
            var content = new StringContent("{ \"to\" : \"eJ6Dd1UQTWajRsYwUHljeC:APA91bG4EPXpR6DNckzMEQ_ZweMsWa2ekRyirtl7hqd0CX8Yi-NldG0siNyURRce_76BNyBaWoA4OXOY2d2qxKoa39O252VzsVv2v980N0-3PO1dIKZhbqcBu2T3rysOvu-QL4WtEwGH\",\r\n  \"notification\": {\r\n      \"title\": \"Lotto\",\r\n      \"body\": \"Testing Notifications\"\r\n      }\r\n}", null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());

        }
    }
}
