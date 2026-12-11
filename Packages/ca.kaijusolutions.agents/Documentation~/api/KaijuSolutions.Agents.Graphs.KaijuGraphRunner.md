<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner"></a>

# Class KaijuGraphRunner

##### Inheritance

System.Object

KaijuGraphRunner

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuGraphRunner : MonoBehaviour
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_Execution_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_Execution"></a>

#### Execution

##### Declaration

```csharp
public GraphExecution Execution { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution") |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_Graph_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_Graph"></a>

#### Graph

##### Declaration

```csharp
public KaijuGraph Graph { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph") |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_TryStart_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphRunner_TryStart_KaijuSolutions_Agents_Graphs_KaijuGraph_KaijuSolutions_Agents_Graphs_GraphExecution__System_Collections_Generic_IReadOnlyDictionary_System_String_KaijuSolutions_Agents_Graphs_GraphValue__"></a>

#### TryStart(KaijuGraph, out GraphExecution, IReadOnlyDictionary&lt;String, GraphValue&gt;)

##### Declaration

```csharp
public bool TryStart(KaijuGraph behavior, out GraphExecution execution, IReadOnlyDictionary<string, GraphValue> inputs = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph") | behavior |  |
| [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution") | execution |  |
| System.Collections.Generic.IReadOnlyDictionary&lt;System.String, [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue")&gt; | inputs |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean |  |