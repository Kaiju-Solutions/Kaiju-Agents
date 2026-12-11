<a id="KaijuSolutions_Agents_Graphs_IGraphAction"></a>

# Interface IGraphAction

One instance per active invocation. Implement Cancel to release owned resources.

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_syntax"></a>

##### Syntax

```csharp
public interface IGraphAction
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Begin_"></a>

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Begin_KaijuSolutions_Agents_Graphs_GraphContext_"></a>

#### Begin(GraphContext)

##### Declaration

```csharp
GraphResult Begin(GraphContext context)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext") | context |  |

##### Returns

| Type | Description |
| --- | --- |
| [GraphResult](KaijuSolutions.Agents.Graphs.GraphResult.md "GraphResult") |  |

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Cancel_"></a>

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Cancel_KaijuSolutions_Agents_Graphs_GraphContext_"></a>

#### Cancel(GraphContext)

##### Declaration

```csharp
void Cancel(GraphContext context)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext") | context |  |

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Tick_"></a>

<a id="KaijuSolutions_Agents_Graphs_IGraphAction_Tick_KaijuSolutions_Agents_Graphs_GraphContext_System_Single_"></a>

#### Tick(GraphContext, Single)

##### Declaration

```csharp
GraphResult Tick(GraphContext context, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext") | context |  |
| System.Single | delta |  |

##### Returns

| Type | Description |
| --- | --- |
| [GraphResult](KaijuSolutions.Agents.Graphs.GraphResult.md "GraphResult") |  |