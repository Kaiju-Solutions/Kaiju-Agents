<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement"></a>

# Class KaijuAreaMovement

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") which looks for handling other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s in a given area.

##### Inheritance

System.Object

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")

KaijuAreaMovement

[KaijuSeparationMovement](KaijuSolutions.Agents.Movement.KaijuSeparationMovement.md "KaijuSeparationMovement")

##### Inherited Members

[KaijuMovement.DefaultWeight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_DefaultWeight "KaijuMovement.DefaultWeight")

[KaijuMovement.OnStarted](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStarted "KaijuMovement.OnStarted")

[KaijuMovement.OnStartedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStartedGlobal "KaijuMovement.OnStartedGlobal")

[KaijuMovement.OnStopped](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStopped "KaijuMovement.OnStopped")

[KaijuMovement.OnStoppedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStoppedGlobal "KaijuMovement.OnStoppedGlobal")

[KaijuMovement.OnPerformed](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformed "KaijuMovement.OnPerformed")

[KaijuMovement.OnPerformedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformedGlobal "KaijuMovement.OnPerformedGlobal")

[KaijuMovement.Agent](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Agent "KaijuMovement.Agent")

[KaijuMovement.Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight")

[KaijuMovement.Initialize(KaijuAgent, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_System_Single_ "KaijuMovement.Initialize(KaijuAgent, float);")

[KaijuMovement.Setup()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Setup "KaijuMovement.Setup();")

[KaijuMovement.Move(Vector2, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Move_Vector2_System_Single_ "KaijuMovement.Move(Vector2, float);")

[KaijuMovement.Move3(Vector3, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Move3_Vector3_System_Single_ "KaijuMovement.Move3(Vector3, float);")

[KaijuMovement.Started()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Started "KaijuMovement.Started();")

[KaijuMovement.Stopped()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Stopped "KaijuMovement.Stopped();")

[KaijuMovement.Performed()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Performed "KaijuMovement.Performed();")

[KaijuMovement.Done()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Done "KaijuMovement.Done();")

[KaijuMovement.Return()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Return "KaijuMovement.Return();")

[KaijuMovement.EditorVisualize(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_Vector3_ "KaijuMovement.EditorVisualize(Vector3);")

[KaijuMovement.EditorVisualizationColor()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualizationColor "KaijuMovement.EditorVisualizationColor();")

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuAreaMovement : KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement__ctor_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Collections_Generic_ICollection_System_UInt32__System_Single_"></a>

#### KaijuAreaMovement(KaijuAgent, Single, ICollection&lt;UInt32&gt;, Single)

Get an area movement.

##### Declaration

```csharp
public KaijuAreaMovement(KaijuAgent agent, float distance = 10F, ICollection<uint> identifiers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | distance | The distance to avoid other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from. |
| System.Collections.Generic.ICollection&lt;System.UInt32&gt; | identifiers | What types of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to avoid. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Identifiers"></a>

#### Identifiers

What types of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to avoid.

##### Declaration

```csharp
public readonly HashSet<uint> Identifiers
```

##### Field Value

| Type | Description |
| --- | --- |
| HashSet&lt;System.UInt32&gt; |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Distance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Distance"></a>

#### Distance

The distance to interact with other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from.

##### Declaration

```csharp
public float Distance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_AddIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_AddIdentifier_System_UInt32_"></a>

#### AddIdentifier(UInt32)

Add an identifier for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public bool AddIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to add. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the identifier was added. |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_AddIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_AddIdentifiers_System_Collections_Generic_ICollection_System_UInt32__"></a>

#### AddIdentifiers(ICollection&lt;UInt32&gt;)

Add identifiers for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public bool AddIdentifiers(ICollection<uint> identifiers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.ICollection&lt;System.UInt32&gt; | identifiers | The identifiers to add. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If any of the identifiers were added. |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_ClearIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_ClearIdentifiers"></a>

#### ClearIdentifiers()

Clear all identifiers of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public void ClearIdentifiers()
```

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_EditorRenderVisualizations_Vector3_"></a>

#### EditorRenderVisualizations(Vector3)

Render the visualization of the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). The position of the [Agent](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Agent "KaijuMovement.Agent").

##### Declaration

```csharp
protected override void EditorRenderVisualizations(Vector3 position)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position |  |

##### Overrides

[KaijuMovement.EditorRenderVisualizations(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorRenderVisualizations_Vector3_ "KaijuMovement.EditorRenderVisualizations(Vector3);")

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Collections_Generic_ICollection_System_UInt32__System_Single_"></a>

#### Initialize(KaijuAgent, Single, ICollection&lt;UInt32&gt;, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
protected void Initialize(KaijuAgent agent, float distance = 10F, ICollection<uint> identifiers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | distance | The distance to avoid other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from. |
| System.Collections.Generic.ICollection&lt;System.UInt32&gt; | identifiers | What types of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to avoid. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_RemoveIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_RemoveIdentifier_System_UInt32_"></a>

#### RemoveIdentifier(UInt32)

Remove an identifier for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public bool RemoveIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to remove. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the identifier was removed. |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_RemoveIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_RemoveIdentifiers_System_Collections_Generic_ICollection_System_UInt32__"></a>

#### RemoveIdentifiers(ICollection&lt;UInt32&gt;)

Remove identifiers for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public bool RemoveIdentifiers(ICollection<uint> identifiers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.ICollection&lt;System.UInt32&gt; | identifiers | The identifiers to remove. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If any of the identifiers were removed. |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_Reset"></a>

#### Reset()

Perform any needed reset operations.

##### Declaration

```csharp
protected override void Reset()
```

##### Overrides

[KaijuMovement.Reset()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Reset "KaijuMovement.Reset();")

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_SetIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_SetIdentifier_System_UInt32_"></a>

#### SetIdentifier(UInt32)

Set the identifier of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public void SetIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to set. |

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_SetIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuAreaMovement_SetIdentifiers_System_Collections_Generic_ICollection_System_UInt32__"></a>

#### SetIdentifiers(ICollection&lt;UInt32&gt;)

Set the identifier of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to interact with.

##### Declaration

```csharp
public void SetIdentifiers(ICollection<uint> identifiers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.ICollection&lt;System.UInt32&gt; | identifiers | The identifiers to set. |