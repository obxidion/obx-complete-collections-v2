using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Controller.Collections;
using MediaBrowser.Controller.Providers;

namespace Jellyfin.Plugin.AutoCollections.ScheduledTasks
{
    public class ExecuteAutoCollectionsTask : IScheduledTask
    {
        private readonly ILogger<AutoCollectionsManager> _logger;
        private readonly AutoCollectionsManager _syncAutoCollectionsManager;

        public ExecuteAutoCollectionsTask(
            IProviderManager providerManager, 
            ICollectionManager collectionManager, 
            ILibraryManager libraryManager, 
            IUserDataManager userDataManager,
            IUserManager userManager,
            ILogger<AutoCollectionsManager> logger, 
            IApplicationPaths applicationPaths)
        {
            _logger = logger;
            _syncAutoCollectionsManager = new AutoCollectionsManager(
                providerManager, 
                collectionManager, 
                libraryManager, 
                userDataManager,
                userManager,
                logger, 
                applicationPaths);
        }

        public Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
        => _syncAutoCollectionsManager.ExecuteAutoCollections(progress, cancellationToken);


        public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
        {
            // Run this task every 24 hours
            yield return new TaskTriggerInfo
            {
                Type = TaskTriggerInfoType.IntervalTrigger,
                IntervalTicks = TimeSpan.FromHours(24).Ticks
            };
        }        public string Name => "OBX Complete Collections V2";
        public string Key => "ObxCompleteCollectionsV2";
        public string Description => "Builds complete movie and TV collections from actor, director, franchise, or advanced rules";
        public string Category => "OBX Complete Collections V2";
    }
}
