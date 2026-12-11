<a id="KaijuSolutions_Agents_Graphs_GraphContext"></a>

# Class GraphContext

##### Inheritance

System.Object

GraphContext

##### Implements

[IReadOnlyGraphContext](KaijuSolutions.Agents.Graphs.IReadOnlyGraphContext.md "IReadOnlyGraphContext")

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_GraphContext_syntax"></a>

##### Syntax

```csharp
public sealed class GraphContext : IReadOnlyGraphContext
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Entity_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Entity"></a>

#### Entity

##### Declaration

```csharp
public Entity Entity { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Entity |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Execution_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Execution"></a>

#### Execution

##### Declaration

```csharp
public GraphExecution Execution { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [GraphExecution](KaijuSolutions.Agents.Graphs.GraphExecution.md "GraphExecution") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_IsActive_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_IsActive"></a>

#### IsActive

##### Declaration

```csharp
public bool IsActive { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_World_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_World"></a>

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

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Get_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Get_System_String_"></a>

#### Get(String)

##### Declaration

```csharp
public GraphValue Get(string key)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | key |  |

##### Returns

| Type | Description |
| --- | --- |
| [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue") |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Set_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Set_System_String_KaijuSolutions_Agents_Graphs_GraphValue_"></a>

#### Set(String, GraphValue)

##### Declaration

```csharp
public void Set(string key, GraphValue value)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | key |  |
| [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue") | value |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Signal_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_Signal_System_String_"></a>

#### Signal(String)

##### Declaration

```csharp
public void Signal(string name)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | name |  |

<a id="KaijuSolutions_Agents_Graphs_GraphContext_TrySet_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphContext_TrySet_System_String_KaijuSolutions_Agents_Graphs_GraphValue_"></a>

#### TrySet(String, GraphValue)

##### Declaration

```csharp
public bool TrySet(string key, GraphValue value)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | key |  |
| [GraphValue](KaijuSolutions.Agents.Graphs.GraphValue.md "GraphValue") | value |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="implements"></a>

### Implements

[IReadOnlyGraphContext](KaijuSolutions.Agents.Graphs.IReadOnlyGraphContext.md "IReadOnlyGraphContext")