using Microsoft.IdentityModel.Tokens;
using Quartz;
using Serilog;
using SS14.MapServer.Configuration;
using SS14.MapServer.MapProcessing;
using SS14.MapServer.MapProcessing.Services;
using SS14.MapServer.Services;

namespace SS14.MapServer.Jobs;

[DisallowConcurrentExecution]
public class SyncMaps : IJob
{
    public const string MapListKey = "Maps";
    public const string SyncAllKey = "SyncAll";
    public const string ForceTiledKey = "ForceTiled";
    public const string GitRefKey = "GitRef";

    private readonly ProcessQueue _processQueue;
    private readonly GitConfiguration _gitConfiguration = new();

    public List<string>? Maps { get; set; }
    public string? GitRef { get; set; }
    public bool SyncAll { get; set; } = false;
    public bool ForceTiled { get; set; } = false;

    public SyncMaps(ProcessQueue processQueue, IConfiguration configuration)
    {
        _processQueue = processQueue;
        configuration.Bind(GitConfiguration.Name, _gitConfiguration);
    }

    public async Task Execute(IJobExecutionContext context)
    {
        if (Maps.IsNullOrEmpty() && !SyncAll)
            throw new JobExecutionException($"Job data value with key ${MapListKey} and type List<string> is missing");

        var processItem = new ProcessItem(
            GitRef ?? _gitConfiguration.Branch,
            Maps!,
            LogCompletion,
            SyncAll: SyncAll,
            ForceTiled: ForceTiled);

        if (!await _processQueue.TryQueueProcessItem(processItem))
            throw new JobExecutionException("Failed to start map sync process. Process queue is full.");
    }

    private void LogCompletion(IServiceProvider _, MapProcessResult value)
    {
        Log.Debug("Finished processing maps for branch/commit {GitRef}. {MapIds}", value.GitRef, value.MapIds);
    }
}
