// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.AI.Projects.Agents.Telemetry;

namespace Azure.AI.Projects.Agents;

public partial class AgentAdministrationClient
{
    /// <summary>
    /// [Protocol Method] Creates the agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult CreateAgent(BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgent(_endpoint, content, options);
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentRequest(content, foundryFeatures, options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordCreateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Creates the agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> CreateAgentAsync(BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgent(_endpoint, content, options);
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentRequest(content, foundryFeatures, options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordCreateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Create a new agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to create/modify. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult CreateAgentVersion(string agentName, BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentVersionRequest(agentName, content, foundryFeatures, options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Create a new agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to create/modify. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> CreateAgentVersionAsync(string agentName, BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentVersionRequest(agentName, content, foundryFeatures, options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Creates a new agent version from code. Uploads the code zip and creates a new version
    /// for an existing agent. The SHA-256 hex digest of the zip is provided in the
    /// `x-ms-code-zip-sha256` header for integrity and dedup.
    /// The request body is multipart/form-data with a JSON metadata part and a binary code part (part order is irrelevant).
    /// Maximum upload size is 250 MB.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName">
    /// The unique name that identifies the agent. Name can be used to retrieve/update/delete the agent.
    /// <list type="bullet"><item><description>Must start and end with alphanumeric characters,</description></item><item><description>Can contain hyphens in the middle</description></item><item><description>Must not exceed 63 characters.</description></item></list>
    /// </param>
    /// <param name="codeZipSha256"> SHA-256 hex digest of the uploaded code zip. Used for change detection (dedup) and integrity verification. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="contentType"> The contentType to use which has the multipart/form-data boundary. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    internal virtual async Task<ClientResult> CreateAgentVersionFromCodeAsync(string agentName, string codeZipSha256, BinaryContent content, string contentType, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);
        try
        {
            using PipelineMessage message = CreateCreateAgentVersionFromCodeRequest(
                agentName: agentName,
                codeZipSha256: codeZipSha256,
                content: content,
                contentType: contentType,
                foundryFeatures: default,
                options: options);
            ClientResult result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception e)
        {
            otelScope?.RecordError(e);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Creates a new agent version from code. Uploads the code zip and creates a new version
    /// for an existing agent. The SHA-256 hex digest of the zip is provided in the
    /// `x-ms-code-zip-sha256` header for integrity and dedup.
    /// The request body is multipart/form-data with a JSON metadata part and a binary code part (part order is irrelevant).
    /// Maximum upload size is 250 MB.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName">
    /// The unique name that identifies the agent. Name can be used to retrieve/update/delete the agent.
    /// <list type="bullet"><item><description>Must start and end with alphanumeric characters,</description></item><item><description>Can contain hyphens in the middle</description></item><item><description>Must not exceed 63 characters.</description></item></list>
    /// </param>
    /// <param name="codeZipSha256"> SHA-256 hex digest of the uploaded code zip. Used for change detection (dedup) and integrity verification. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="contentType"> The contentType to use which has the multipart/form-data boundary. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    internal virtual ClientResult CreateAgentVersionFromCode(string agentName, string codeZipSha256, BinaryContent content, string contentType, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);
        try
        {
            using PipelineMessage message = CreateCreateAgentVersionFromCodeRequest(
                agentName: agentName,
                codeZipSha256: codeZipSha256,
                content: content,
                contentType: contentType,
                foundryFeatures: default,
                options: options);
            ClientResult result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception e)
        {
            otelScope?.RecordError(e);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Create a new agent version from a manifest.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to create a version for. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult CreateAgentVersionFromManifest(string agentName, BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);

        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentVersionFromManifestRequest(
                agentName: agentName,
                content: content,
                foundryFeatures: default,
                options: options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Create a new agent version from a manifest.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to create a version for. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> CreateAgentVersionFromManifestAsync(string agentName, BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgentVersion(_endpoint, agentName, content, options);

        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentVersionFromManifestRequest(
                agentName: agentName,
                content: content,
                foundryFeatures: default,
                options: options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordCreateAgentVersionResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Creates an agent from a manifest.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult CreateAgentFromManifest(BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgent(_endpoint, content, options);

        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentFromManifestRequest(
                content: content,
                foundryFeatures: default,
                options:options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordCreateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Creates an agent from a manifest.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> CreateAgentFromManifestAsync(BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartCreateAgent(_endpoint, content, options);

        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateCreateAgentFromManifestRequest(
                content: content,
                foundryFeatures: default,
                options: options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordCreateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary> Retrieves a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="agentVersion"> The version of the agent to retrieve. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectsAgentVersion> GetAgentVersion(string agentName, string agentVersion, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        ClientResult result = GetAgentVersion(agentName, agentVersion, cancellationToken.ToRequestOptions());
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary> Retrieves a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="agentVersion"> The version of the agent to retrieve. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectsAgentVersion>> GetAgentVersionAsync(string agentName, string agentVersion, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        ClientResult result = await GetAgentVersionAsync(agentName, agentVersion, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary>
    /// [Protocol Method] Updates the agent by adding a new version if there are any changes to the agent definition.
    /// If no changes, returns the existing agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult UpdateAgent(string agentName, BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartUpdateAgent(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateUpdateAgentRequest(agentName, content, foundryFeatures, options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordUpdateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Updates the agent by adding a new version if there are any changes to the agent definition.
    /// If no changes, returns the existing agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> UpdateAgentAsync(string agentName, BinaryContent content, string foundryFeatures = default, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartUpdateAgent(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateUpdateAgentRequest(agentName, content, foundryFeatures, options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordUpdateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Updates the agent from a manifest by adding a new version if there are any changes to the agent definition.
    /// If no changes, returns the existing agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to update. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult UpdateAgentFromManifest(string agentName, BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartUpdateAgent(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateUpdateAgentFromManifestRequest(
                agentName: agentName,
                content: content,
                foundryFeatures: default,
                options: options);
            var result = ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
            otelScope?.RecordUpdateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Updates the agent from a manifest by adding a new version if there are any changes to the agent definition.
    /// If no changes, returns the existing agent version.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to update. </param>
    /// <param name="content"> The content to send as the body of the request. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="content"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> UpdateAgentFromManifestAsync(string agentName, BinaryContent content, RequestOptions options = null)
    {
        using var otelScope = OpenTelemetryScope.StartUpdateAgent(_endpoint, agentName, content, options);
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(content, nameof(content));

        try
        {
            using PipelineMessage message = CreateUpdateAgentFromManifestRequest(
                agentName: agentName,
                content: content,
                foundryFeatures: default,
                options: options);
            var result = ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
            otelScope?.RecordUpdateAgentResponse(result, message.BufferResponse);
            return result;
        }
        catch (Exception ex)
        {
            otelScope?.RecordError(ex);
            throw;
        }
    }

    /// <summary>
    /// [Protocol Method] Retrieves the agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult GetAgent(string agentName, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        using PipelineMessage message = CreateGetAgentRequest(agentName, options);
        return ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
    }

    /// <summary>
    /// [Protocol Method] Retrieves the agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> GetAgentAsync(string agentName, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        using PipelineMessage message = CreateGetAgentRequest(agentName, options);
        return ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
    }

    /// <summary>
    /// [Protocol Method] Deletes an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult DeleteAgent(string agentName, RequestOptions options)
    {
        return DeleteAgent(agentName: agentName, force: null, options: options);
    }

    /// <summary>
    /// [Protocol Method] Deletes an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the agent even if its versions have active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult DeleteAgent(string agentName, bool? force, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        using PipelineMessage message = CreateDeleteAgentRequest(agentName, force, options);
        return ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
    }

    /// <summary>
    /// [Protocol Method] Deletes an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> DeleteAgentAsync(string agentName, RequestOptions options)
    {
        return await DeleteAgentAsync(agentName: agentName, force: null, options: options).ConfigureAwait(false);
    }

    /// <summary>
    /// [Protocol Method] Deletes an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the agent even if its versions have active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> DeleteAgentAsync(string agentName, bool? force, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        using PipelineMessage message = CreateDeleteAgentRequest(agentName, force, options);
        return ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
    }

    /// <summary>
    /// [Protocol Method] Retrieves a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="agentVersion"> The version of the agent to retrieve. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult GetAgentVersion(string agentName, string agentVersion, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        using PipelineMessage message = CreateGetAgentVersionRequest(agentName, agentVersion, options);
        return ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
    }

    /// <summary>
    /// [Protocol Method] Retrieves a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="agentVersion"> The version of the agent to retrieve. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> GetAgentVersionAsync(string agentName, string agentVersion, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        using PipelineMessage message = CreateGetAgentVersionRequest(agentName, agentVersion, options);
        return ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
    }

    /// <summary>
    /// [Protocol Method] Deletes a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult DeleteAgentVersion(string agentName, string agentVersion, RequestOptions options)
    {
        return DeleteAgentVersion(
            agentName: agentName,
            agentVersion: agentVersion,
            force: null,
            options
        );
    }

    /// <summary>
    /// [Protocol Method] Deletes a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the version even if it has active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual ClientResult DeleteAgentVersion(string agentName, string agentVersion, bool? force, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        using PipelineMessage message = CreateDeleteAgentVersionRequest(agentName, agentVersion, force, options);
        return ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
    }

    /// <summary>
    /// [Protocol Method] Deletes a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> DeleteAgentVersionAsync(string agentName, string agentVersion, RequestOptions options)
    {
        return await DeleteAgentVersionAsync(
            agentName: agentName,
            agentVersion: agentVersion,
            force: null,
            options: options
        ).ConfigureAwait(false);
    }

    /// <summary>
    /// [Protocol Method] Deletes a specific version of an agent.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the version even if it has active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="options"> The request options, which can override default behaviors of the client pipeline on a per-call basis. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual async Task<ClientResult> DeleteAgentVersionAsync(string agentName, string agentVersion, bool? force, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        using PipelineMessage message = CreateDeleteAgentVersionRequest(agentName, agentVersion, force, options);
        return ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
    }
}
