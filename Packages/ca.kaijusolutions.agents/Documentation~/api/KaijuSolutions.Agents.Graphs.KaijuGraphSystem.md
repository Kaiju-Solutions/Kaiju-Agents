<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem"></a>

# Class KaijuGraphSystem

##### Inheritance

System.Object

KaijuGraphSystem

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_syntax"></a>

##### Syntax

```csharp
public class KaijuGraphSystem : SystemBase
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_PlannerExpansionsPerTick_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_PlannerExpansionsPerTick"></a>

#### PlannerExpansionsPerTick

##### Declaration

```csharp
public int PlannerExpansionsPerTick { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_OnUpdate_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_OnUpdate"></a>

#### OnUpdate()

##### Declaration

```csharp
protected override void OnUpdate()
```

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_Start_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_Start_Entity_KaijuSolutions_Agents_Graphs_KaijuGraph_KaijuSolutions_Agents_Graphs_GraphServices_System_Collections_Generic_IReadOnlyDictionary_System_String_KaijuSolutions_Agents_Graphs_GraphValue__"></a>

#### Start(Entity, KaijuGraph, GraphServices, IReadOnlyDictionary&lt;String, GraphValue&gt;)

##### Declaration

```csharp
public GraphExecution Start(Entity entity, KaijuGraph graph, GraphServices services = null, IReadOnlyDictionary<string, GraphValue> inputs = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Entity | entity |  |
| [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph") | graph |  |
| [GraphServices](KaijuSolutions.Agents.Graphs.GraphServices.md "GraphServices") | services |  |
| System.Collections.Generic.IReadOnlyDictionary&lt;System.String, [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue")&gt; | inputs |  |

##### Returns

| Type | Description |
| --- | --- |
| [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution") |  |

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_TryGetExecution_"></a>

<a id="KaijuSolutions_Agents_Graphs_KaijuGraphSystem_TryGetExecution_Entity_KaijuSolutions_Agents_Graphs_GraphExecution__"></a>

#### TryGetExecution(Entity, out GraphExecution)

##### Declaration

```csharp
public bool TryGetExecution(Entity entity, out GraphExecution execution)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Entity | entity |  |
| [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution") | execution |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean |  |