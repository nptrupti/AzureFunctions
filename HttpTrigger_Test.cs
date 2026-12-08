using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace HttpTrigger.FunctionTest;

public class HttpTrigger_Test
{
    // This is a simple HTTP trigger function that logs a message and returns a welcome response.
    //Test
    private readonly ILogger<HttpTrigger_Test> _logger;

    public HttpTrigger_Test(ILogger<HttpTrigger_Test> logger)
    {
        _logger = logger;
    }

    [Function("HttpTrigger_Test")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}