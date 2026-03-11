using Hangfire;
using System.Linq.Expressions;
using Template.Application.Common;

namespace Template.Infrastructure.BackgroundJobs.Services;

public class HangfireService : IBackgroundService
{

    public string Enqueue<T>(Expression<Action<T>> call) => BackgroundJob.Enqueue(call);

    public string Enqueue<T>(Expression<Func<T, Task>> call) => BackgroundJob.Enqueue(call);

    public string Schedule<T>(Expression<Action<T>> call, TimeSpan delay) => BackgroundJob.Schedule(call, delay);

    public string Schedule<T>(Expression<Func<T, Task>> call, TimeSpan delay) => BackgroundJob.Schedule(call, delay);

    public string Schedule<T>(Expression<Action<T>> call, DateTimeOffset enqueueAt) => BackgroundJob.Schedule(call, enqueueAt);

    public string Schedule<T>(Expression<Func<T, Task>> call, DateTimeOffset enqueueAt) => BackgroundJob.Schedule(call, enqueueAt);

    public string ContinueJobWith<T>(string parentId, Expression<Action<T>> call) => BackgroundJob.ContinueJobWith(parentId, call);

    public string ContinueJobWith<T>(string parentId, Expression<Func<T, Task>> call) => BackgroundJob.ContinueJobWith(parentId, call);
}
