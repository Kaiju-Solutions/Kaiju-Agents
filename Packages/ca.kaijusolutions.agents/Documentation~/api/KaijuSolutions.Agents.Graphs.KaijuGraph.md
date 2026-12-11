<a id="KaijuSolutions_Agents_Graphs_KaijuGraph"></a>

# Class KaijuGraph

Shared player asset compiled by the Kaiju Graph Toolkit importers.

##### Inheritance

System.Object

KaijuGraph

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuGraph : ScriptableObject
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Entry_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Entry"></a>

#### Entry

##### Declaration

```csharp
public int Entry { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Family_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Family"></a>

#### Family

##### Declaration

```csharp
public GraphFamily Family { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphFamily](KaijuSolutions.Agents.Graphs.GraphFamily.md "GraphFamily") |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_SourceId_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_SourceId"></a>

#### SourceId

##### Declaration

```csharp
public Hash128 SourceId { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Hash128 |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_StepCount_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_StepCount"></a>

#### StepCount

##### Declaration

```csharp
public int StepCount { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Variables_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Variables"></a>

#### Variables

##### Declaration

```csharp
public IReadOnlyList<GraphVariable> Variables { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyList&lt;[GraphVariable](KaijuSolutions.Agents.Graphs.GraphVariable.md "GraphVariable")&gt; |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Create_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_Create_KaijuSolutions_Agents_Graphs_GraphFamily_System_Int32_KaijuSolutions_Agents_Graphs_GraphVariable___KaijuSolutions_Agents_Graphs_GraphStep___Hash128_"></a>

#### Create(GraphFamily, Int32, GraphVariable[], GraphStep[], Hash128)

##### Declaration

```csharp
public static KaijuGraph Create(GraphFamily family, int entry, GraphVariable[] variables, GraphStep[] steps, Hash128 sourceId = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [GraphFamily](KaijuSolutions.Agents.Graphs.GraphFamily.md "GraphFamily") | family |  |
| System.Int32 | entry |  |
| [GraphVariable](KaijuSolutions.Agents.Graphs.GraphVariable.md "GraphVariable")[] | variables |  |
| [GraphStep](KaijuSolutions.Agents.Graphs.GraphStep.md "GraphStep")[] | steps |  |
| Hash128 | sourceId |  |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph") |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_InspectStep_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_InspectStep_System_Int32_"></a>

#### InspectStep(Int32)

##### Declaration

```csharp
public GraphStep InspectStep(int index)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Int32 | index |  |

##### Returns

| Type | Description |
| --- | --- |
| [GraphStep](KaijuSolutions.Agents.Graphs.GraphStep.md "GraphStep") |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_NodeLabel_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraph_NodeLabel_Hash128_"></a>

#### NodeLabel(Hash128)

##### Declaration

```csharp
public string NodeLabel(Hash128 id)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Hash128 | id |  |

##### Returns

| Type | Description |
| --- | --- |
| System.String |  |