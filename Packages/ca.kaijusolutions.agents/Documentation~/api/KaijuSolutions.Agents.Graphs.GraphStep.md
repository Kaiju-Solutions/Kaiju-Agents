<a id="KaijuSolutions_Agents_Graphs_GraphStep"></a>

# Class GraphStep

##### Inheritance

System.Object

GraphStep

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_GraphStep_syntax"></a>

##### Syntax

```csharp
[Serializable]
public sealed class GraphStep
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Graphs_GraphStep_BaseScore"></a>

#### BaseScore

##### Declaration

```csharp
public float BaseScore
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Bindings"></a>

#### Bindings

##### Declaration

```csharp
public GraphBinding[] Bindings
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphBinding](KaijuSolutions.Agents.Graphs.GraphBinding.md "GraphBinding")[] |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Children"></a>

#### Children

##### Declaration

```csharp
public int[] Children
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32[] |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Completion"></a>

#### Completion

##### Declaration

```csharp
public StateCompletion Completion
```

##### Field Value

| Type | Description |
| --- | --- |
| [StateCompletion](KaijuSolutions.Agents.Graphs.StateCompletion.md "StateCompletion") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Considerations"></a>

#### Considerations

##### Declaration

```csharp
public GraphConsideration[] Considerations
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphConsideration](KaijuSolutions.Agents.Graphs.GraphConsideration.md "GraphConsideration")[] |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Cost"></a>

#### Cost

##### Declaration

```csharp
public float Cost
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Duration"></a>

#### Duration

##### Declaration

```csharp
public float Duration
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Effects"></a>

#### Effects

##### Declaration

```csharp
public GraphFact[] Effects
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphFact](KaijuSolutions.Agents.Graphs.GraphFact.md "GraphFact")[] |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Eligibility"></a>

#### Eligibility

##### Declaration

```csharp
public GraphGuard Eligibility
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphGuard](KaijuSolutions.Agents.Graphs.GraphGuard.md "GraphGuard") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_EnterAction"></a>

#### EnterAction

##### Declaration

```csharp
public string EnterAction
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_ExitAction"></a>

#### ExitAction

##### Declaration

```csharp
public string ExitAction
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Graph"></a>

#### Graph

##### Declaration

```csharp
public KaijuGraph Graph
```

##### Field Value

| Type | Description |
| --- | --- |
| [KaijuGraph](KaijuSolutions.Agents.Graphs.KaijuGraph.md "KaijuGraph") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Guard"></a>

#### Guard

##### Declaration

```csharp
public GraphGuard Guard
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphGuard](KaijuSolutions.Agents.Graphs.GraphGuard.md "GraphGuard") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Id"></a>

#### Id

##### Declaration

```csharp
public Hash128 Id
```

##### Field Value

| Type | Description |
| --- | --- |
| Hash128 |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Key"></a>

#### Key

##### Declaration

```csharp
public string Key
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Label"></a>

#### Label

##### Declaration

```csharp
public string Label
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Op"></a>

#### Op

##### Declaration

```csharp
public GraphOp Op
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphOp](KaijuSolutions.Agents.Graphs.GraphOp.md "GraphOp") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Preconditions"></a>

#### Preconditions

##### Declaration

```csharp
public GraphFact[] Preconditions
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphFact](KaijuSolutions.Agents.Graphs.GraphFact.md "GraphFact")[] |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Reactive"></a>

#### Reactive

##### Declaration

```csharp
public bool Reactive
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Retries"></a>

#### Retries

##### Declaration

```csharp
public int Retries
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Score"></a>

#### Score

##### Declaration

```csharp
public GraphScore Score
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphScore](KaijuSolutions.Agents.Graphs.GraphScore.md "GraphScore") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Scorer"></a>

#### Scorer

##### Declaration

```csharp
public string Scorer
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_SwitchMargin"></a>

#### SwitchMargin

##### Declaration

```csharp
public float SwitchMargin
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Timeout"></a>

#### Timeout

##### Declaration

```csharp
public float Timeout
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Graphs_GraphStep_Transitions"></a>

#### Transitions

##### Declaration

```csharp
public GraphTransition[] Transitions
```

##### Field Value

| Type | Description |
| --- | --- |
| [GraphTransition](KaijuSolutions.Agents.Graphs.GraphTransition.md "GraphTransition")[] |  |