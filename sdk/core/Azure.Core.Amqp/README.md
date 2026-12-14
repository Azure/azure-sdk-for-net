# Azure Core AMQP shared client library for .NET

Azure.Core.Amqp contains AMQP primitives. 

`AmqpUtf8String.FromBytes` creates a validated AMQP string value for existing UTF-8
bytes without creating an intermediate managed string.

```C# Snippet:AmqpUtf8StringValue
ReadOnlyMemory<byte> utf8Bytes = "order-created"u8.ToArray();
AmqpUtf8String value = AmqpUtf8String.FromBytes(utf8Bytes);
```

The value borrows the bytes. When serializing an `AmqpAnnotatedMessage` with
`ToBytes()`, keep the bytes valid and unchanged until the call returns. Retain
the memory for every later serialization that uses the value. Malformed UTF-8
is rejected at creation; serialization throws `InvalidOperationException` if
the borrowed bytes have become invalid UTF-8.

`AmqpAnnotatedMessage` supports the value in application properties, message
annotations, delivery annotations, and the footer. Received values are ordinary
strings. This release does not enable support in Service Bus, Event Hubs, or
the WebJobs extensions. Those client libraries must explicitly adopt the type
and document their memory lifetimes for sends, retries, buffering, and batches.
