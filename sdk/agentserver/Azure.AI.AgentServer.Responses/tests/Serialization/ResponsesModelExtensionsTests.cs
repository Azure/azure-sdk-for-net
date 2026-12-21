// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable OPENAI001

using System.ClientModel.Primitives;
using Azure.AI.AgentServer.Responses.Models;
using NUnit.Framework;
using OpenAI.Responses;

namespace Azure.AI.AgentServer.Responses.Tests.Serialization;

public class ResponsesModelExtensionsTests
{
    [Test]
    public void StreamingUpdateSetters_AssignTypedProperties()
    {
        StreamingResponseUpdate update = Read<StreamingResponseUpdate>(
            """{"type":"response.output_text.delta","sequence_number":1,"item_id":"msg_1","output_index":0,"content_index":0,"delta":"a","logprobs":[]}""");

        update.ItemId = "msg_2";
        update.OutputIndex = 3;
        update.Delta = "b";

        var typed = (StreamingResponseOutputTextDeltaUpdate)update;
        Assert.That(typed.ItemId, Is.EqualTo("msg_2"));
        Assert.That(typed.OutputIndex, Is.EqualTo(3));
        Assert.That(typed.Delta, Is.EqualTo("b"));
        Assert.That(update.ItemId, Is.EqualTo("msg_2"));

        var wire = ModelReaderWriter.Write(update).ToString();
        Assert.That(wire, Does.Contain("\"item_id\":\"msg_2\""));
        Assert.That(wire, Does.Contain("\"output_index\":3"));
        Assert.That(wire, Does.Contain("\"delta\":\"b\""));
    }

    [Test]
    public void StreamingUpdateDeltaSetter_ConvertsToBinaryDataForFunctionArguments()
    {
        StreamingResponseUpdate update = Read<StreamingResponseUpdate>(
            """{"type":"response.function_call_arguments.delta","sequence_number":1,"item_id":"fc_1","output_index":0,"delta":"{"}""");

        update.Delta = "{\"a\":1}";

        var typed = (StreamingResponseFunctionCallArgumentsDeltaUpdate)update;
        Assert.That(typed.Delta.ToString(), Is.EqualTo("{\"a\":1}"));
    }

    [Test]
    public void StreamingUpdateDeltaSetter_AssignsInputDeltaForCustomToolCalls()
    {
        StreamingResponseUpdate update = Read<StreamingResponseUpdate>(
            """{"type":"response.custom_tool_call_input.delta","sequence_number":1,"item_id":"ctc_1","output_index":0,"delta":"a"}""");

        update.Delta = "b";

        Assert.That(((StreamingResponseCustomToolCallInputDeltaUpdate)update).InputDelta, Is.EqualTo("b"));
        Assert.That(update.Delta, Is.EqualTo("b"));
        Assert.That(ModelReaderWriter.Write(update).ToString(), Does.Contain("\"delta\":\"b\""));
    }

    [Test]
    public void StreamingUpdateSetters_NullOnRequiredTypedProperty_Throws()
    {
        StreamingResponseUpdate update = Read<StreamingResponseUpdate>(
            """{"type":"response.function_call_arguments.delta","sequence_number":1,"item_id":"fc_1","output_index":0,"delta":"{"}""");

        Assert.Throws<ArgumentNullException>(() => update.OutputIndex = null);
        Assert.Throws<ArgumentNullException>(() => update.Delta = null);
        Assert.Throws<ArgumentNullException>(() => update.ItemId = null);

        var wire = ModelReaderWriter.Write(update).ToString();
        Assert.That(wire, Does.Contain("\"output_index\":0"));
        Assert.That(wire, Does.Contain("\"delta\":\"{\""));
    }

    [Test]
    public void McpToolCallStatus_UnknownValue_ReturnsNull()
    {
        var item = Read<McpToolCallItem>(
            """{"type":"mcp_call","id":"mcp_1","server_label":"s","name":"t","arguments":"{}","status":"some_future_status"}""");

        Assert.That(item.Status, Is.Null);
    }

    [Test]
    public void McpToolCallStatus_KnownValue_RoundTrips()
    {
        var item = Read<McpToolCallItem>(
            """{"type":"mcp_call","id":"mcp_1","server_label":"s","name":"t","arguments":"{}","status":"completed"}""");

        Assert.That(item.Status, Is.EqualTo(McpToolCallStatus.Completed));
    }

    private static T Read<T>(string json) where T : IPersistableModel<T>
        => ModelReaderWriter.Read<T>(BinaryData.FromString(json))!;
}
