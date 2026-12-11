<a id="KaijuSolutions_Agents_Graphs_GraphServices"></a>

# Class GraphServices

##### Inheritance

System.Object

GraphServices

###### **Namespace**: [KaijuSolutions.Agents.Graphs](KaijuSolutions.Agents.Graphs.md "KaijuSolutions.Agents.Graphs")

<a id="KaijuSolutions_Agents_Graphs_GraphServices_syntax"></a>

##### Syntax

```csharp
public sealed class GraphServices
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Graphs_GraphServices_Actions"></a>

#### Actions

##### Declaration

```csharp
public readonly Dictionary<string, Func<IGraphAction>> Actions
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.Dictionary&lt;System.String, System.Func&lt;[IGraphAction](KaijuSolutions.Agents.Graphs.IGraphAction.md "IGraphAction")&gt;&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphServices_Events"></a>

#### Events

##### Declaration

```csharp
public readonly Dictionary<string, Action<GraphContext>> Events
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.Dictionary&lt;System.String, System.Action&lt;[GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext")&gt;&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphServices_Policies"></a>

#### Policies

##### Declaration

```csharp
public readonly Dictionary<string, Func<IGraphAction>> Policies
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.Dictionary&lt;System.String, System.Func&lt;[IGraphAction](KaijuSolutions.Agents.Graphs.IGraphAction.md "IGraphAction")&gt;&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphServices_Predicates"></a>

#### Predicates

##### Declaration

```csharp
public readonly Dictionary<string, Func<IReadOnlyGraphContext, bool>> Predicates
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.Dictionary&lt;System.String, System.Func&lt;[IReadOnlyGraphContext](KaijuSolutions.Agents.Graphs.IReadOnlyGraphContext.md "IReadOnlyGraphContext"), System.Boolean&gt;&gt; |  |

<a id="KaijuSolutions_Agents_Graphs_GraphServices_Scorers"></a>

#### Scorers

##### Declaration

```csharp
public readonly Dictionary<string, Func<IReadOnlyGraphContext, float>> Scorers
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.Dictionary&lt;System.String, System.Func&lt;[IReadOnlyGraphContext](KaijuSolutions.Agents.Graphs.IReadOnlyGraphContext.md "IReadOnlyGraphContext"), System.Single&gt;&gt; |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Graphs_GraphServices_RegisterAction_"></a>

<a id="KaijuSolutions_Agents_Graphs_GraphServices_RegisterAction_System_String_System_Action_KaijuSolutions_Agents_Graphs_GraphContext__"></a>

#### RegisterAction(String, Action&lt;GraphContext&gt;)

##### Declaration

```csharp
public void RegisterAction(string key, Action<GraphContext> callback)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.String | key |  |
| System.Action&lt;[GraphContext](KaijuSolutions.Agents.Graphs.GraphContext.md "GraphContext")&gt; | callback |  |