using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json; // A library to parse JSON
using System.Text; // A library to encode strings
using run_api_scripts.Models;

public class ApiCaller
{
    // The base url of the api
    private string baseUrl;

    // The http client to send requests
    private HttpClient httpClient;

    // The api response object
    private ApiResponse apiResponse;

    // The authorization bearer token
    private string bearerToken;

    private DeleteApiResponse deleteApiResponse;
    // The constructor that takes the base url as a parameter
    public ApiCaller(string baseUrl)
    {
        this.baseUrl = baseUrl;
        this.httpClient = new HttpClient();
        this.apiResponse = null; // Initialize the api response as null
        this.bearerToken = null; // Initialize the bearer token as null
    }

    // A method that logs in to the api with the given username and password and gets the authorization bearer token
    public async Task<string> Login()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.monnify.com/api/v1/auth/login");

        request.Headers.Add("Authorization", "Basic TUtfUFJPRF9QS1oyVFhZNjJWOlYzTVgzQ1ZEOTAwV01KUEwwWUw2R0U1TlhTQUxWSkQ3");
        // Send a POST request to the login api and get the response
        HttpResponseMessage response = await httpClient.SendAsync(request);

        // Check if the response is successful
        if (response.IsSuccessStatusCode)
        {
            // Read the response content as a string
            string content = await response.Content.ReadAsStringAsync();

            // Parse the JSON content into a LoginResponse object
            LoginResponse loginResponse = JsonConvert.DeserializeObject<LoginResponse>(content);

            // Get the authorization bearer token from the login response object
            this.bearerToken = loginResponse.responseBody.accessToken;

            return content;
        }
        else
        {
            // Throw an exception if the response is not successful
            throw new Exception($"The login failed with status code {response.StatusCode}");
        }
    }

    public async Task<string> DeletePaycode(string paycodeReference)
    {
        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, baseUrl + "/api/v1/paycode/" + paycodeReference);
        if (this.bearerToken == null)
        {
            await this.Login();
        }
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", this.bearerToken);
        HttpResponseMessage response = await httpClient.SendAsync(request);
        string content = "";
        if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
           return $"The paycode with reference {paycodeReference} was not found";
        }
        // Check if the response is successful
        if (response.IsSuccessStatusCode)
        {
            // Read the response content as a string
            content = await response.Content.ReadAsStringAsync();

            // Parse the JSON content into an ApiResponse object
            this.deleteApiResponse = JsonConvert.DeserializeObject<DeleteApiResponse>(content);
        }
        else
        {
            // Throw an exception if the response is not successful
            return $"The api call failed with status code {response.StatusCode}";
        }
        return content;
    }
    // A method that calls the api with the given parameters and returns the response as a string
    public async Task<string> CallApi(string? transactionReference = null,
        string? beneficiaryName = null,
        string? transactionStatus=null,
        long? from=null,
        long? to=null)
    {
        // Check if the bearer token is not null
        if (this.bearerToken != null)
        {
            StringBuilder queryBuilder = new StringBuilder("?");

            if (!string.IsNullOrEmpty(transactionReference))
                queryBuilder.Append($"transactionReference={transactionReference}&");

            if (!string.IsNullOrEmpty(beneficiaryName))
                queryBuilder.Append($"beneficiaryName={beneficiaryName}&");

            if (!string.IsNullOrEmpty(transactionStatus))
                queryBuilder.Append($"transactionStatus={transactionStatus}&");

            if (from.HasValue)
                queryBuilder.Append($"from={from}&");

            if (to.HasValue)
                queryBuilder.Append($"to={to}&");

            // Remove the trailing '&' character
            string query = queryBuilder.ToString().TrimEnd('&');
            // Create a request object with the GET method and the query url
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, baseUrl + "/api/v1/paycode" + query);

            // Add the authorization header with the bearer token to the request object
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", this.bearerToken);

            // Send the request to the api and get the response
            HttpResponseMessage response = await httpClient.SendAsync(request);

            // Check if the response is successful
            if (response.IsSuccessStatusCode)
            {
                // Read the response content as a string
                string content = await response.Content.ReadAsStringAsync();

                // Parse the JSON content into an ApiResponse object
                this.apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                return content;
            }
            else
            {
                // Throw an exception if the response is not successful
                throw new Exception($"The api call failed with status code {response.StatusCode}");
            }
        }
        else
        {
            // Throw an exception if the bearer token is null
            throw new Exception("The bearer token is null. Please login first.");
        }
    }

    // A method that returns the stored api response object
    public ApiResponse GetApiResponse()
    {
        return this.apiResponse;
    }
}