// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Data.Tables;

#nullable disable

namespace Azure.Data.Tables
{
    /// <summary>
    ///  Provides a container for content encoded using multipart/form-data MIME type.
    /// </summary>
    internal class RequestRequestContent : RequestContent
    {
        #region Fields

        private const string SP = " ";
        private const string ColonSP = ": ";
        private const string CRLF = "\r\n";
        private const int DefaultHeaderAllocation = 2 * 1024;

        private readonly Request _request;

        #endregion Fields

        #region Construction

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestRequestContent"/> class.
        /// </summary>
        /// <param name="request">The <see cref="Request"/> instance to encapsulate.</param>
        public RequestRequestContent(Request request)
        {
            Argument.AssertNotNull(request, nameof(request));
            this._request = request;
        }

        #endregion Construction

        #region Dispose

        /// <summary>
        ///  Frees resources held by the <see cref="MultipartContent"/> object.
        /// </summary>
        public override void Dispose()
        {
            _request.Dispose();
        }

        #endregion Dispose

        #region Serialization

        public override async Task WriteToAsync(Stream stream, CancellationToken cancellationToken)
        {
            Argument.AssertNotNull(stream, nameof(stream));

            byte[] header = SerializeHeader();
            await stream.WriteAsync(header, 0, header.Length, cancellationToken).ConfigureAwait(false);

            if (_request.Content != null)
            {
                await _request.Content.WriteToAsync(stream, cancellationToken).ConfigureAwait(false);
            }
        }

        public override void WriteTo(Stream stream, CancellationToken cancellationToken)
        {
            Argument.AssertNotNull(stream, nameof(stream));

            byte[] header = SerializeHeader();
            stream.Write(header, 0, header.Length);

            if (_request.Content != null)
            {
                _request.Content.WriteTo(stream, cancellationToken);
            }
        }

        /// <summary>
        /// Computes the length of the stream if possible.
        /// </summary>
        /// <param name="length">The computed length of the stream.</param>
        /// <returns><c>true</c> if the length has been computed; otherwise <c>false</c>.</returns>
        public override bool TryComputeLength(out long length)
        {
            // We have four states we could be in:
            //   1. We have content and the stream came back as a null or non-seekable
            //   2. We have content and the stream is seekable, so we know its length
            //   3. We don't have content
            //
            // For #1, we return false.
            // For #2, we return true & the size of our headers + the content length
            // For #3, we return true & the size of our headers

            bool hasContent = _request.Content != null;
            length = 0;

            // Cases #1, #2, #3
            if (hasContent)
            {
                if (!_request!.Content!.TryComputeLength(out length))
                {
                    length = 0;
                    return false;
                }
            }

            HeaderWriter writer = default;
            WriteHeader(ref writer);
            length += writer.Length;
            return true;
        }

        /// <summary>
        /// Builds the complete UTF-8 header for a single stream write.
        /// </summary>
        private byte[] SerializeHeader()
        {
            StringBuilder message = new StringBuilder(DefaultHeaderAllocation);
            var writer = new HeaderWriter(message);
            WriteHeader(ref writer);
            return Encoding.UTF8.GetBytes(message.ToString());
        }

        /// <summary>
        /// Emits the shared HTTP header layout with whole fields separated by ASCII delimiters.
        /// The delimiters keep UTF-8 surrogate fallback independent between fields.
        /// </summary>
        /// <param name="writer">The per-call counting or building state.</param>
        private void WriteHeader(ref HeaderWriter writer)
        {
            writer.Append(_request.Method.ToString());
            writer.Append(SP);
            writer.Append(_request.Uri.ToString());
            writer.Append(SP);
            writer.Append("HTTP/1.1");
            writer.Append(CRLF);

            // Only insert host header if not already present.
            if (!_request.Headers.TryGetValue("Host", out _))
            {
                writer.Append("Host");
                writer.Append(ColonSP);
                writer.Append(_request.Uri.Host);
                writer.Append(CRLF);
            }

            foreach (HttpHeader header in _request.Headers)
            {
                writer.Append(header.Name);
                writer.Append(ColonSP);
                writer.Append(header.Value);
                writer.Append(CRLF);
            }

            writer.Append(CRLF);
        }

        /// <summary>
        /// A default writer counts UTF-8 bytes; a writer with a builder appends fragments instead.
        /// </summary>
        private struct HeaderWriter
        {
            private readonly StringBuilder _message;

            /// <summary>
            /// Initializes a writer that appends to the supplied header builder.
            /// </summary>
            public HeaderWriter(StringBuilder message)
            {
                _message = message;
                Length = 0;
            }

            /// <summary>
            /// Gets the accumulated UTF-8 byte count in counting mode.
            /// </summary>
            public long Length { get; private set; }

            /// <summary>
            /// Appends or counts a fragment, treating null like string concatenation.
            /// </summary>
            public void Append(string value)
            {
                if (_message != null)
                {
                    _message.Append(value);
                }
                else if (value != null)
                {
                    Length += Encoding.UTF8.GetByteCount(value);
                }
            }
        }

        #endregion Serialization
    }
}
