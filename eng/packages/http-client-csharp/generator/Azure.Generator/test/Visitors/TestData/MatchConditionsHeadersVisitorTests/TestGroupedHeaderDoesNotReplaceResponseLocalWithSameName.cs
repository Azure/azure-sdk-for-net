public global::Azure.Response<int> Foo(global::Azure.Response result, global::Azure.MatchConditions matchConditions = default)
{
    result = this.Send(matchConditions);
    int value = 42;
    return global::Azure.Response.FromValue(value, result);
}
