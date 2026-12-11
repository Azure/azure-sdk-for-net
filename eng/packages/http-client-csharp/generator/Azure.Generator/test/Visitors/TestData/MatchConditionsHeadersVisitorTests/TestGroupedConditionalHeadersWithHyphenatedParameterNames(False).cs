using global::Azure.Core.HttpMessage message = this.CreateFooRequest(matchConditions, context);
return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
