global::Samples.Argument.AssertNotNull(body, nameof(body));

using global::System.ClientModel.MultiPartFormContent content = body.ToMultipartFormContent(_modelReaderWriterOptions);
using global::Azure.Core.RequestContent requestContent = global::Azure.Core.RequestContent.Create(content);
return this.Upload(requestContent, content.MediaType, cancellationToken.ToRequestContext());
