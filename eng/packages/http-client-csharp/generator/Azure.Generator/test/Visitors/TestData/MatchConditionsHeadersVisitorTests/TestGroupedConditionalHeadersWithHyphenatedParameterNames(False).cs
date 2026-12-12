public virtual async global::System.Threading.Tasks.Task<global::Azure.Response> FooAsync(global::Azure.MatchConditions matchConditions, global::Azure.RequestContext context)
{
    using global::Azure.Core.HttpMessage message = this.CreateFooRequest(matchConditions, context);
    return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
}
