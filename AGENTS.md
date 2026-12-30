# Working on Binance.Net

For library development, use this file. For code that consumes the library, read the [Binance.Net skill](.claude/skills/binance-net/SKILL.md). [llms.txt](llms.txt) indexes the remaining documentation.

## Repository layout

- [Client interfaces](Binance.Net/Interfaces/Clients/) — public endpoint signatures and XML documentation.
- [Clients](Binance.Net/Clients/) — REST, WebSocket, and Shared API implementations, grouped by API and transport.
- [Models](Binance.Net/Objects/Models/), [options](Binance.Net/Objects/Options/), and [enums](Binance.Net/Enums/) — wire models and configuration.
- [Unit tests](Binance.Net.UnitTests/) — request/response fixtures, subscription validation, and example compilation.
- [AI-friendly examples](Examples/ai-friendly/) — complete consumer programs.

Choose the API and topic from the matching client interface.

- REST and WebSocket clients expose `SpotApi`, `UsdFuturesApi` (USDⓈ-M), and `CoinFuturesApi` (COIN-M). Place operations under `ExchangeData`, `Account`, or `Trading` as appropriate. Spot REST also exposes `Agent`.
- REST also exposes [GeneralApi](Binance.Net/Interfaces/Clients/GeneralApi/IBinanceRestClientGeneralApi.cs) for product-specific topics such as `SimpleEarn`, `SubAccount`, and `Brokerage`. Check neighboring methods when routing `/sapi/` endpoints because some belong to `SpotApi`.
- On socket clients, distinguish one-time WebSocket API requests from stream subscriptions. Match the method or stream name, address, and authentication flow for the selected market.

## Build and validation

Run commands from the repository root. Use the SDK configured in the [build workflow](.github/workflows/dotnet.yml). Targets and dependencies are defined in the [library project](Binance.Net/Binance.Net.csproj).

```sh
dotnet restore Binance.Net.sln
dotnet build Binance.Net.sln --no-restore
dotnet test Binance.Net.UnitTests/Binance.Net.UnitTests.csproj --no-build
```

Debug builds select a subset of frameworks. Run this command to check every supported target.

```sh
dotnet build Binance.Net/Binance.Net.csproj -p:BuildAllFrameworks=true
```

Run focused tests for the change. For edits to consumer examples, run the compilation test.

```sh
dotnet test Binance.Net.UnitTests/Binance.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```

That test compiles the examples. It does not execute their exchange operations or validate Markdown snippets. Leave integration tests disabled during routine validation. Do not make live authenticated exchange calls during these checks.

## Implementation conventions

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties.
- Use the matching client interface and a neighboring endpoint implementation as the starting point. Preserve endpoint metadata, serialization, signing, rate limits, and cancellation behavior.
- Update public interfaces and XML documentation together with implementations. Add meaningful request/response or subscription coverage when behavior changes.
- Reuse the existing test structures. Add fixtures under the matching API and topic. Pair [RestRequestTests](Binance.Net.UnitTests/RestRequestTests.cs) with [Endpoints](Binance.Net.UnitTests/Endpoints/), [SocketRequestTests](Binance.Net.UnitTests/SocketRequestTests.cs) with [Socket](Binance.Net.UnitTests/Socket/), and [SocketSubscriptionTests](Binance.Net.UnitTests/SocketSubscriptionTests.cs) with [Subscriptions](Binance.Net.UnitTests/Subscriptions/).
- Use `SharedApi` (V2) for new adapters and preserve `SharedClient` (V1) compatibility. Match native behavior and verify trading modes, quantity units, and capability support separately for spot, USDⓈ-M, and COIN-M.
- Preserve serialization compatibility. Follow neighboring models for `[SerializationModel]` and register new serialized types and response wrappers in [BinanceSourceGenerationContext](Binance.Net/Converters/BinanceSourceGenerationContext.cs).
- Keep changes compatible with every target in the library project. Gate framework-specific APIs where required.

## Naming

Use these terms for new public C# names. Keep existing public signatures compatible. Preserve Binance's exact field names and values in JSON mappings, requests, and XML documentation.

| Binance term | Library term |
| --- | --- |
| Market or Instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for network names in parameters and models, including deposit and withdrawal networks. Preserve the exact spelling and casing because supported networks change frequently.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`, as in [BinanceOrderBookEntry](Binance.Net/Objects/Models/BinanceOrderBookEntry.cs).
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [BinanceExchange](Binance.Net/BinanceExchange.cs). Create REST parameters with `new Parameters(BinanceExchange._parameterSerializationSettings)`. These settings serialize decimals as strings, repeat array values, and preserve parameter order.

Pass typed values directly to `parameters.Add`. Override serialization only where the API requires a different format. For example, [spot exchange information](Binance.Net/Clients/SpotApi/Rest/BinanceRestClientSpotApiExchangeData.cs) accepts multiple symbols as a JSON array in the `symbols` parameter.

Keep signing in [BinanceAuthenticationProvider](Binance.Net/BinanceAuthenticationProvider.cs). Preserve the sorted `BinanceExchange._socketParameterSignSettings` for WebSocket signatures. For endpoints accepting `recvWindow`, follow the neighboring method's `receiveWindow` override and client default in milliseconds.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Symbol or contract type, when applicable
2. Symbol
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Receive window, when supported
8. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="symbol">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket methods, use the Binance request method (for example `trades.aggregate`) or stream pattern (for example `&lt;symbol&gt;@aggTrade`) in the endpoint block. Document subscription callbacks, cancellation, and the returned subscription. Follow the [spot socket exchange data interface](Binance.Net/Interfaces/Clients/SpotApi/IBinanceSocketClientSpotApiExchangeData.cs) for single-symbol and multiple-symbol overloads.

## AI documentation ownership

- [SKILL.md](.claude/skills/binance-net/SKILL.md) owns consumer conventions and routes to detailed skill references.
- [API surfaces](.claude/skills/binance-net/references/api-surfaces.md) owns endpoint routing. [Usage](.claude/skills/binance-net/references/usage.md) owns snippets.
- Link to those files instead of repeating API guides here or in tool-specific instructions.
- Keep skill links relative. References outside the skill are checkout-only. Packaged guidance must remain usable without repository sources.
- The project packs [.claude/skills](.claude/skills/) into `skills/` in NuGet. After changing its layout, inspect package entries and verify referenced resources are included.
