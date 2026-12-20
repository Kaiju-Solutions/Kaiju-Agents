<a id="KaijuSolutions_Agents_Graphs_GraphExecution"></a>

# Class GraphExecution

##### Inheritance

System.Object

GraphExecution

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_syntax"></a>

##### Syntax

```csharp
public sealed class GraphExecution
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Context_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Context"></a>

#### Context

##### Declaration

```csharp
public GraphContext Context { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Entity_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Entity"></a>

#### Entity

##### Declaration

```csharp
public Entity Entity { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Entity |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Result_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Result"></a>

#### Result

##### Declaration

```csharp
public GraphResult Result { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphResult](KaijuSolutions.Agents.Graphs.GraphResult.md "GraphResult") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Services_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Services"></a>

#### Services

##### Declaration

```csharp
public GraphServices Services { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphServices](KaijuSolutions.Agents.Graphs.GraphServices.md "GraphServices") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_TickNumber_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_TickNumber"></a>

#### TickNumber

##### Declaration

```csharp
public ulong TickNumber { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.UInt64 |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_World_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_World"></a>

#### World

##### Declaration

```csharp
public World World { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| World |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Cancel_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Cancel"></a>

#### Cancel()

##### Declaration

```csharp
public void Cancel()
```

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_GetActiveNodes_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_GetActiveNodes_System_Collections_Generic_List_UnityEngine_Hash128__"></a>

#### GetActiveNodes(List&lt;UnityEngine.Hash128&gt;)

##### Declaration

```csharp
public void GetActiveNodes(List<UnityEngine.Hash128> destination)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.List&lt;UnityEngine.Hash128&gt; | destination |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_GetCallStack_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_GetCallStack_System_Collections_Generic_List_KaijuSolutions_Agents_Graphs_GraphLocation__"></a>

#### GetCallStack(List&lt;GraphLocation&gt;)

##### Declaration

```csharp
public void GetCallStack(List<GraphLocation> destination)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.List&lt;[GraphLocation](KaijuSolutions.Agents.Graphs.GraphLocation.md "GraphLocation")&gt; | destination |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Signal_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Signal_System_String_"></a>

#### Signal(String)

##### Declaration

```csharp
public void Signal(string name)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | name |  |

<a id="events"></a>

### Events

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Decision"></a>

#### Decision

##### Declaration

```csharp
public event Action<ulong, KaijuGraph, UnityEngine.Hash128, string, float> Decision
```

##### Event Type

| Type | Description |
| --- | --- |
| System.Action&lt;System.UInt64, [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph"), UnityEngine.Hash128, System.String, System.Single&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_TickFinished"></a>

#### TickFinished

##### Declaration

```csharp
public event Action<GraphExecution> TickFinished
```

##### Event Type

| Type | Description |
| --- | --- |
| System.Action&lt;[GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution")&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphExecution_Trace"></a>

#### Trace

##### Declaration

```csharp
public event Action<ulong, KaijuGraph, UnityEngine.Hash128, GraphResult> Trace
```

##### Event Type

| Type | Description |
| --- | --- |
| System.Action&lt;System.UInt64, [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph"), UnityEngine.Hash128, [GraphResult](KaijuSolutions.Agents.Graphs.GraphResult.md "GraphResult")&gt; |  |