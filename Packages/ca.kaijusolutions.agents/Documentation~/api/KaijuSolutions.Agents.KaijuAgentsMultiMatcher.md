<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher"></a>

# Class KaijuAgentsMultiMatcher

Helper to match multiple [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") instances together which all must succeed.

##### Inheritance

System.Object

KaijuAgentsMultiMatcher

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_syntax"></a>

##### Syntax

```csharp
[Serializable]
public class KaijuAgentsMultiMatcher
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers"></a>

#### Matchers

[KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") instances to compare where they all must pass their condition.

##### Declaration

```csharp
public List<KaijuAgentsMatcher> Matchers { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.List&lt;[KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher")&gt; |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matched_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matched_System_String_"></a>

#### Matched(String)

Get if this is a match.

##### Declaration

```csharp
public bool Matched(string value)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | value | The value to match against. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the value matches all the KaijuSolutions.Agents.KaijuAgentsMultiMatcher.matchers to see if they all pass. |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Int16"></a>

#### Implicit(KaijuAgentsMultiMatcher to Int16)

Implicit conversion to a short integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator short (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int16 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Int32"></a>

#### Implicit(KaijuAgentsMultiMatcher to Int32)

Implicit conversion to an integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator int (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Int64"></a>

#### Implicit(KaijuAgentsMultiMatcher to Int64)

Implicit conversion to a long integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator long (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int64 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_Int16_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;Int16&gt;)

Implicit conversion to a nullable short integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator short? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Int16&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_Int32_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;Int32&gt;)

Implicit conversion to a nullable integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator int? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Int32&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_Int64_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;Int64&gt;)

Implicit conversion to a nullable long integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator long? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Int64&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_UInt16_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;UInt16&gt;)

Implicit conversion to a nullable unsigned short integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator ushort? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.UInt16&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_UInt32_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;UInt32&gt;)

Implicit conversion to a nullable unsigned integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator uint? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.UInt32&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_Nullable_System_UInt64_"></a>

#### Implicit(KaijuAgentsMultiMatcher to Nullable&lt;UInt64&gt;)

Implicit conversion to a nullable unsigned long integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator ulong? (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.UInt64&gt; | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_String"></a>

#### Implicit(KaijuAgentsMultiMatcher to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.KaijuAgentsMultiMatcher.ToString method. |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_UInt16"></a>

#### Implicit(KaijuAgentsMultiMatcher to UInt16)

Implicit conversion to an unsigned short integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator ushort (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.UInt16 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_UInt32"></a>

#### Implicit(KaijuAgentsMultiMatcher to UInt32)

Implicit conversion to an unsigned integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator uint (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.UInt32 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMultiMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMultiMatcher__System_UInt64"></a>

#### Implicit(KaijuAgentsMultiMatcher to UInt64)

Implicit conversion to an unsigned long integer based on the number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers").

##### Declaration

```csharp
public static implicit operator ulong (KaijuAgentsMultiMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.UInt64 | The number of [Matchers](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md#KaijuSolutions_Agents_KaijuAgentsMultiMatcher_Matchers "KaijuAgentsMultiMatcher.Matchers"). |