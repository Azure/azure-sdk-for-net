global::Samples.Argument.AssertNotNull(key, nameof(key));
global::Samples.Argument.AssertNotNull(value, nameof(value));

using global::Azure.Core.Pipeline.DiagnosticScope scope = _testClientClientDiagnostics.CreateScope("ResponseTypeResource.AddTag");
scope.Start();
try
{
    if (await CanUseTagResourceAsync(cancellationToken).ConfigureAwait(false))
    {
        global::Azure.Response<global::Azure.ResourceManager.Resources.TagResource> originalTags = await GetTagResource().GetAsync(cancellationToken).ConfigureAwait(false);
        originalTags.Value.Data.TagValues[key] = value;
        await GetTagResource().CreateOrUpdateAsync(global::Azure.WaitUntil.Completed, originalTags.Value.Data, cancellationToken).ConfigureAwait(false);
        global::Azure.RequestContext context = new global::Azure.RequestContext
        {
            CancellationToken = cancellationToken
        };
        global::Azure.Core.HttpMessage message = _testClientRestClient.CreateGetRequest(global::System.Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
        global::Azure.Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
        global::Azure.Response<global::Samples.ResponseTypeData> response = global::Azure.Response.FromValue(global::Samples.ResponseTypeData.FromResponse(result), result);
        return global::Azure.Response.FromValue(new global::Samples.ResponseTypeResource(Client, response.Value), response.GetRawResponse());
    }
    else
    {
        global::Samples.ResponseTypeData current = (await GetAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Value.Data;
        global::Samples.ResponseTypeData patch = new global::Samples.ResponseTypeData();
        foreach (global::System.Collections.Generic.KeyValuePair<string, string> tag in current.Tags)
        {
            patch.Tags.Add(tag);
        }
        patch.Tags[key] = value;
        global::Azure.Response<global::Samples.ResponseTypeResource> result = await UpdateAsync(patch, cancellationToken: cancellationToken).ConfigureAwait(false);
        return global::Azure.Response.FromValue(result.Value, result.GetRawResponse());
    }
}
catch (global::System.Exception e)
{
    scope.Failed(e);
    throw;
}
