namespace Shopping.Web
{
    public class LoggingDelegatingHandler(ILogger<LoggingDelegatingHandler> logger) : DelegatingHandler
    {
        private readonly ILogger _logger = logger;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //using (LogContext.PushProperty("HttpRequestId", Guid.NewGuid()))
            {
                //логгируем body запроса
                string requestBody = request.Content != null ? await request.Content.ReadAsStringAsync() : "Empty";
                _logger.LogInformation($"{request}{Environment.NewLine}Body: {requestBody}");

                try
                {
                    //отправляем http запрос
                    HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
                    //обрабатываем ответ, логгируем body ответа
                    string responseBody = response.Content != null ? await response.Content.ReadAsStringAsync() : "Empty";
                    _logger.LogInformation($"{response}{Environment.NewLine}Body: {responseBody}");

                    response.EnsureSuccessStatusCode();
                    return response;
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "An error occur when retrieving response for "+ request.RequestUri!.AbsoluteUri);
                }
                return null;
            }
        }
    }
}
