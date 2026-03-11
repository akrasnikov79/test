using System.Linq.Expressions;
using Template.Domain.Common.Interfaces;

namespace Template.Application.Common;

/// <summary>
/// Provides an abstraction for enqueuing and scheduling background jobs.
/// </summary>
public interface IBackgroundService : ITransientService
{
    /// <summary>
    /// Enqueues a fire-and-forget background job using a synchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the method to execute.</param>
    /// <returns>The identifier of the enqueued job.</returns> 
    string Enqueue<T>(Expression<Action<T>> call);

    /// <summary>
    /// Enqueues a fire-and-forget background job using an asynchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the asynchronous method to execute.</param>
    /// <returns>The identifier of the enqueued job.</returns> 
    string Enqueue<T>(Expression<Func<T, Task>> call);

    /// <summary>
    /// Schedules a background job to run after a specified delay using a synchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the method to execute.</param>
    /// <param name="delay">The delay after which the job should execute.</param>
    /// <returns>The identifier of the scheduled job.</returns> 
    string Schedule<T>(Expression<Action<T>> call, TimeSpan delay);

    /// <summary>
    /// Schedules a background job to run after a specified delay using an asynchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the asynchronous method to execute.</param>
    /// <param name="delay">The delay after which the job should execute.</param>
    /// <returns>The identifier of the scheduled job.</returns> 
    string Schedule<T>(Expression<Func<T, Task>> call, TimeSpan delay);

    /// <summary>
    /// Schedules a background job to run at a specific time using a synchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the method to execute.</param>
    /// <param name="enqueueAt">The time at which the job should execute.</param>
    /// <returns>The identifier of the scheduled job.</returns> 
    string Schedule<T>(Expression<Action<T>> call, DateTimeOffset enqueueAt);

    /// <summary>
    /// Schedules a background job to run at a specific time using an asynchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="call">The expression that identifies the asynchronous method to execute.</param>
    /// <param name="enqueueAt">The time at which the job should execute.</param>
    /// <returns>The identifier of the scheduled job.</returns> 
    string Schedule<T>(Expression<Func<T, Task>> call, DateTimeOffset enqueueAt);

    /// <summary>
    /// Creates a continuation job that runs after the specified parent job using a synchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="parentId">The identifier of the parent job.</param>
    /// <param name="call">The expression that identifies the method to execute.</param>
    /// <returns>The identifier of the continuation job.</returns> 
    string ContinueJobWith<T>(string parentId, Expression<Action<T>> call);

    /// <summary>
    /// Creates a continuation job that runs after the specified parent job using an asynchronous action. 
    /// </summary>
    /// <typeparam name="T">The service type that contains the target method.</typeparam>
    /// <param name="parentId">The identifier of the parent job.</param>
    /// <param name="call">The expression that identifies the asynchronous method to execute.</param>
    /// <returns>The identifier of the continuation job.</returns> 
    string ContinueJobWith<T>(string parentId, Expression<Func<T, Task>> call);
}
