using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace run_api_scripts
{
    public static class InsertDrawDetails
    {
        private static string constring = "Data Source=DESKTOP-LKOSQ35\\SQLEXPRESS; Initial Catalog=GIWebApi; Integrated Security=True;";
        public static async Task CallWinningAPI(string drawdate, string drawtime)
        {
            string url = "http://media.bmg.ng:80/giwebapi/api/InstantGameWinning";
            string gameType = "QuickWin";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var requestBody = new
                    {
                        drawdate = drawdate,
                        drawtime = drawtime,
                        gameType = gameType
                    };
                    var response = await client.PostAsJsonAsync(url, requestBody);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public static async Task CallApiForDateRange(DateTime fromDate, DateTime toDate)
        {
            string apiUrl = "https://pg.bmg.ng/giwebapi/api/viewResult";
            string mobileno = "07042175924";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    while (fromDate <= toDate)
                    {
                        var requestBody = new
                        {
                            mobileno = mobileno,
                            from_date = fromDate.ToString("yyyyMMdd"),
                            to_date = fromDate.ToString("yyyyMMdd")
                        };

                        var response = await client.PostAsJsonAsync(apiUrl, requestBody);

                        if (response.IsSuccessStatusCode)
                        {
                            var result = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonSerializer.Deserialize<Responsebody>(result);
                            Type apiResponseType = apiResponse.GetType();

                            if (apiResponse?.Status == "0")
                            {
                                var apiResult = apiResponse.result;
                                foreach (var item in apiResult)
                                {
                                    string drawname = item.Game_name.ToString();
                                    string winning_balls = item.Winning_no.ToString().Replace(",", ";");
                                    string machine_balls = item.Forecasting_balls.ToString().Replace(",", ";");
                                    string drawdatetime = item.Draw_date.ToString();
                                    string drawdate = Convert.ToDateTime(drawdatetime.Split(' ')[0]).ToString("yyyyMMdd");
                                    string drawtime = drawdatetime.Split(' ')[1] + " " + drawdatetime.Split(' ')[2];
                                    if (drawname.Contains("5/90") || drawname.Contains("5/99"))
                                    {
                                        InsertIntoDrawTable(drawname, drawdate, drawtime, winning_balls, machine_balls);
                                    }
                                }
                            }
                            //string filename = "DrawResult.txt";
                            //await WriteToFile(filename, $"API response for date {fromDate.ToString("yyyyMMdd")}: {result}");
                        }
                        else
                        {
                            Console.WriteLine("API call failed with status code: " + response.StatusCode);
                        }

                        fromDate = fromDate.AddDays(1);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while calling the API: " + ex.Message);
                }
            }
        }
        public static void InsertIntoDrawTable(string drawname, string drawdate, string drawtime, string winning_balls, string machine_balls)
        {
            SqlConnection conn = new SqlConnection(constring);
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "USP_INSERT_DRAW_DETAILS";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@drawname", drawname);
            cmd.Parameters.AddWithValue("@drawdate", drawdate);
            cmd.Parameters.AddWithValue("@drawtime", drawtime);
            cmd.Parameters.AddWithValue("@winning_balls", winning_balls);
            cmd.Parameters.AddWithValue("@machine_balls", machine_balls);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static async Task WriteToFile(string filename, string content)
        {
            using (StreamWriter writer = new StreamWriter(filename, true))
            {
                await writer.WriteLineAsync(content);
            }
        }
    }
}
