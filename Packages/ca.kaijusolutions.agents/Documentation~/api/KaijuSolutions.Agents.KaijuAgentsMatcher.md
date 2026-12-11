<a id="KaijuSolutions_Agents_KaijuAgentsMatcher"></a>

# Class KaijuAgentsMatcher

Helper to allow for matching and comparing objects.

##### Inheritance

System.Object

KaijuAgentsMatcher

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_syntax"></a>

##### Syntax

```csharp
[Serializable]
public class KaijuAgentsMatcher
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher__ctor_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher__ctor_System_String_KaijuSolutions_Agents_KaijuAgentsMatcher_KaijuAgentsMatcherMode_"></a>

#### KaijuAgentsMatcher(String, KaijuAgentsMatcher.KaijuAgentsMatcherMode)

Create a matcher.

##### Declaration

```csharp
public KaijuAgentsMatcher(string match = "", KaijuAgentsMatcher.KaijuAgentsMatcherMode mode = KaijuAgentsMatcher.KaijuAgentsMatcherMode.Equal)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | match | The string to match against. |
| [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") | mode | The mode for how to compare the KaijuSolutions.Agents.KaijuAgentsMatcher.match. |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_mode"></a>

#### mode

The mode for how to compare the KaijuSolutions.Agents.KaijuAgentsMatcher.match value.

##### Declaration

```csharp
public KaijuAgentsMatcher.KaijuAgentsMatcherMode mode
```

##### Field Value

| Type | Description |
| --- | --- |
| [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_Match_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_Match"></a>

#### Match

The string the match against.

##### Declaration

```csharp
public string Match { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_Matched_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_Matched_System_String_"></a>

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
| System.Boolean | If the value matches the KaijuSolutions.Agents.KaijuAgentsMatcher.match parameter given the [mode](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_mode "KaijuAgentsMatcher.mode"). |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMatcher__KaijuSolutions_Agents_KaijuAgentsMatcher_KaijuAgentsMatcherMode"></a>

#### Implicit(KaijuAgentsMatcher to KaijuAgentsMatcher.KaijuAgentsMatcherMode)

Implicit conversion to a [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") from the [mode](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_mode "KaijuAgentsMatcher.mode").

##### Declaration

```csharp
public static implicit operator KaijuAgentsMatcher.KaijuAgentsMatcherMode(KaijuAgentsMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") | The [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") from the [mode](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_mode "KaijuAgentsMatcher.mode"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMatcher__System_Nullable_KaijuSolutions_Agents_KaijuAgentsMatcher_KaijuAgentsMatcherMode_"></a>

#### Implicit(KaijuAgentsMatcher to Nullable&lt;KaijuAgentsMatcher.KaijuAgentsMatcherMode&gt;)

Implicit conversion to a nullable [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") from the [mode](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_mode "KaijuAgentsMatcher.mode").

##### Declaration

```csharp
public static implicit operator KaijuAgentsMatcher.KaijuAgentsMatcherMode? (KaijuAgentsMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;[KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode")&gt; | The [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode") from the [mode](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_mode "KaijuAgentsMatcher.mode"). |

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuAgentsMatcher_op_Implicit_KaijuSolutions_Agents_KaijuAgentsMatcher__System_String"></a>

#### Implicit(KaijuAgentsMatcher to String)

Implicit conversion to a string from the [Match](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_Match "KaijuAgentsMatcher.Match").

##### Declaration

```csharp
public static implicit operator string (KaijuAgentsMatcher m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") | m | The matcher. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the [Match](KaijuSolutions.Agents.KaijuAgentsMatcher.md#KaijuSolutions_Agents_KaijuAgentsMatcher_Match "KaijuAgentsMatcher.Match"). |