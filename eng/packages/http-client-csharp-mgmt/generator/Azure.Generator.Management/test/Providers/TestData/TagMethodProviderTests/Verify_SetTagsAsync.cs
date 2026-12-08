global::Samples.Argument.AssertNotNull(tags, nameof(tags));

using global::Azure.Core.Pipeline.DiagnosticScope scope = _testClientClientDiagnostics.CreateScope("ResponseTypeResource.SetTags");
scope.Start();
try
{
    if (await CanUseTagResourceAsync(cancellationToken).ConfigureAwait(false))
    {
        global::Azure.ResourceManager.Resources.TagResourceData tagData = new global::Azure.ResourceManager.Resources.TagResourceData(new global::Azure.ResourceManager.Resources.Models.Tag());
        tagData.TagValues.ReplaceWith(tags);
        await GetTagResource().CreateOrUpdateAsync(global::Azure.WaitUntil.Completed, tagData, cancellationToken).ConfigureAwait(false);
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
        patch.Tags.ReplaceWith(tags);
        global::Azure.Response<global::Samples.ResponseTypeResource> result = await UpdateAsync(patch, cancellationToken: cancellationToken).ConfigureAwait(false);
        return global::Azure.Response.FromValue(result.Value, result.GetRawResponse());
    }
}
catch (global::System.Exception e)
{
    scope.Failed(e);
    throw;
}
