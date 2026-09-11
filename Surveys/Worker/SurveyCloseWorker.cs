namespace Surveys.Worker
{
    public class SurveyCloseWorker : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (stoppingToken.IsCancellationRequested)
            {
                //Code
            }

            await Task.Delay(1000);
        }
    }
}