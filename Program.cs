using run_api_scripts;
using run_api_scripts.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class Responsebody
{
    public string Status { get; set; }
    public string Description { get; set; }
    public DateTime Generatedtime { get; set; }
    public List<GameResult> result { get; set; }

}
public class GameResult
{
    public string Game_name { get; set; }
    public string Winning_no { get; set; }
    public string Forecasting_balls { get; set; }
    public string Draw_date { get; set; }
    public string Game_group_id { get; set; }

    //public static GameResult FromJson(string json)
    //{
    //    return JsonConvert.DeserializeObject<GameResult>(json);
    //}
}
public class Program
{
    
    public static async Task Main()
    {
        var mName = new MethodNameReflection();
        mName.Run();
        return;
        var runner = new RunPHPCode();
        runner.Run();
        //string filePath = "D:\\run_api_scripts\\MSA_request_response_logs.xlsx";
        //string filePath = "C:\\Users\\dbhar\\Downloads\\march.txt";
        //var logFileProcesso = new LargeLogFileProcessor();
        //logFileProcesso.ProcessLargeLogFile(filePath);
        //var excelProcessor = new ExcelDataProcessor();
        //excelProcessor.ProcessExcelFile(filePath);
        //var result = ProcessLogs.ProcessLogsFromDb();
        ////ProcessLogs.ProcessJsonInLog();
        //foreach (var item in result)
        //{
        //    Console.WriteLine(item.ElementAt(0));
        //    Console.WriteLine(item.ElementAt(1));
        //    Console.WriteLine();
        //}        
        //DateTime currentDate = DateTime.Now;

        //for (int i = 0; i < 5; i++)
        //{
        //    DateTime fromDate = currentDate.AddMonths(-(i+1)).Date;
        //    DateTime toDate = currentDate.AddMonths(-i).Date;
        //    await CallApiForDateRange(fromDate, toDate);
        //}

        //string drawTime = "10:15 AM";
        //string drawDate = "20230616";
        //DateTime startTime = DateTime.Parse(drawTime);

        //TimeSpan interval = TimeSpan.FromMinutes(5);
        //DateTime currentTime = startTime;

        //DateTime endTime = DateTime.Today.AddDays(1).AddTicks(-1);
        //while(currentTime < endTime)
        //{
        //    await CallWinningAPI(drawDate, currentTime.ToString("hh:mm tt"));
        //    currentTime = currentTime.Add(interval);
        //}
        //// Create an instance of the ApiCaller class with the base url
        //ApiCaller apiCaller = new ApiCaller("https://api.monnify.com");

        //// Call the api with some parameters and get the response as a string
        //await apiCaller.Login();
        //string response = await apiCaller.CallApi(transactionStatus:"PENDING");

        //// Print the response
        //Console.WriteLine(response);

        //// Get the stored api response object
        //ApiResponse apiResponse = apiCaller.GetApiResponse();

        //foreach(var content in apiResponse.ResponseBody.Content)
        //{
        //    string paycodeReference = content.PaycodeReference;
        //    float amount = content.Amount;
        //    float fees = content.Fee;
        //    if(amount < 100.00)
        //    {
        //        string paycodeDeleteResponse = await apiCaller.DeletePaycode(paycodeReference);
        //    }
        //}
        //// Access some properties of the api response object
        //Console.WriteLine(apiResponse.ResponseMessage);
        //Console.WriteLine(apiResponse.ResponseBody.Content[0].Paycode);
    }
    
}
