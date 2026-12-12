public virtual async global::System.Threading.Tasks.Task<global::Azure.Response> FooAsync(global::Azure.ETag requiredMatch, global::Azure.RequestConditions requestConditions, global::Azure.RequestContext context)
{
    if ((requestConditions?.IfMatch != null))
    {
        throw new global::System.ArgumentException("Service does not support the If-Match header for this operation.");
    }
    if ((requestConditions?.IfUnmodifiedSince != null))
    {
        throw new global::System.ArgumentException("Service does not support the If-Unmodified-Since header for this operation.");
    }

    using global::Azure.Core.HttpMessage message = this.CreateFooRequest(requiredMatch, requestConditions, context);
    return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
}
