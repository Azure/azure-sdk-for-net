# Azure Core AMQP shared client library for .NET

Azure.Core.Amqp contains AMQP primitives. 

`AmqpUtf8String.FromBytes` creates a validated AMQP string value for existing
UTF-8 bytes without creating an intermediate managed string.

```C# Snippet:AmqpUtf8StringDescriptor
ReadOnlyMemory<byte> utf8Bytes = Encoding.UTF8.GetBytes("order-created");
AmqpUtf8String value = AmqpUtf8String.FromBytes(utf8Bytes);
```

The value borrows the bytes. Keep them valid and unchanged through each
serialization that uses the value. For sends, completion includes retries; when
adding the value to a message batch, keep the bytes valid and unchanged until
the batch is disposed. Malformed UTF-8 is rejected at creation, and
serialization throws `InvalidOperationException` if the borrowed bytes have
become invalid UTF-8.

`AmqpAnnotatedMessage` supports the value in application properties, message
annotations, delivery annotations, and the footer. Received values are ordinary
strings. Use `AmqpUtf8String` for an AMQP string-valued application property
when your input is already UTF-8. Existing byte arrays and array segments
continue to represent AMQP binary values. If you already have a managed string,
add that string directly instead of encoding it first.

Each client library must explicitly adopt this type and document its memory
lifetimes for sends, retries, buffering, and batches.

```C# Snippet:AmqpUtf8ApplicationProperty
var message = new AmqpAnnotatedMessage(
    AmqpMessageBody.FromData(new[] { ReadOnlyMemory<byte>.Empty }));
ReadOnlyMemory<byte> utf8Bytes = Encoding.UTF8.GetBytes("order-created");
message.ApplicationProperties["eventType"] = AmqpUtf8String.FromBytes(utf8Bytes);
```
