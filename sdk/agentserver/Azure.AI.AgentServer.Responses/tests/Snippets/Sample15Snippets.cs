// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Runtime.CompilerServices;
using Azure.AI.AgentServer.Responses;
using Azure.AI.AgentServer.Responses.Models;
using NUnit.Framework;
using OpenAI.Responses;

namespace Azure.AI.AgentServer.Responses.Tests.Snippets
{
    /// <summary>
    /// Code snippets backing Sample15_Annotations.md. Compiled to prevent rot.
    /// </summary>
    [TestFixture]
    [Explicit("Snippets are compiled to prevent rot but require a running server to execute.")]
    public class Sample15Snippets
    {
        [Test]
        public void StartServer()
        {
            #region Snippet:Responses_Sample15_StartServer

            ResponsesServer.Run<FileAnnotationsHandler>();

            #endregion
        }

        [Test]
        public void Implement_FileAnnotationsHandler()
        {
        }

        #region Snippet:Responses_Sample15_FileAnnotationsHandler

        public class FileAnnotationsHandler : ResponseHandler
        {
            public override async IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
                CreateResponseOptions request,
                ResponseContext context,
                [EnumeratorCancellation] CancellationToken cancellationToken)
            {
                var stream = new ResponseEventStream(context, request);

                yield return stream.EmitCreated();
                yield return stream.EmitInProgress();

                // Mix different annotation types on the same message.
                // file_path — references a file by ID in your own store.
                // file_citation — cites a file stored in your own file store.
                // url_citation — cites a web URL referenced in the text.
                var annotations = new ResponseMessageAnnotation[]
                {
                    new FilePathMessageAnnotation("/reports/monthly-summary.pdf", 0),
                    new FilePathMessageAnnotation("/exports/data.csv", 1),
                    new FilePathMessageAnnotation("/images/chart.png", 2),
                    new FileCitationMessageAnnotation("/sources/research-paper.pdf", 3, "research-paper.pdf"),
                    new UriCitationMessageAnnotation(new Uri("https://example.com/docs/guide"), 0, 29, "Developer Guide"),
                };

                // Emit a message with the annotations attached to the text content.
                foreach (var evt in stream.EmitOutputItemMessage(
                    "Here are your files and sources.",
                    annotations))
                {
                    yield return evt;
                }

                yield return stream.EmitCompleted();
                await Task.CompletedTask;
            }
        }

        #endregion
    }
}
