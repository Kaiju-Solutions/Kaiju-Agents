using KaijuSolutions.Agents.Graphs;
using UnityEngine;
using UnityEngine.SceneManagement;
using KaijuSolutions.Agents.Learning;
using Unity.InferenceEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using Unity.MLAgents.Sensors;

namespace KaijuSolutions.Agents.Samples.VisualDecisions
{
    /// <summary>Creates the rescue scene and supplies the graph with its pickup action.</summary>
    public sealed class RescueDecisions : MonoBehaviour, IGraphServiceProvider
    {
        [SerializeField] private Material rescueMaterial;
        private GameObject survivor;
        private KaijuGraphRunner runner;

        private void Start()
        {
            var camera = new GameObject("Camera").AddComponent<Camera>();
            SceneManager.MoveGameObjectToScene(camera.gameObject, gameObject.scene);
            camera.transform.SetPositionAndRotation(new Vector3(0, 2, -5), Quaternion.Euler(15, 0, 0));
            var light = new GameObject("Sun").AddComponent<Light>();
            SceneManager.MoveGameObjectToScene(light.gameObject, gameObject.scene);
            light.type = LightType.Directional;
            survivor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            if (rescueMaterial) survivor.GetComponent<Renderer>().sharedMaterial = rescueMaterial;
            SceneManager.MoveGameObjectToScene(survivor, gameObject.scene);
            survivor.name = "Survivor";
            survivor.transform.position = Vector3.right;
            survivor.transform.localScale = Vector3.one * 0.4f;
            gameObject.SetActive(false);
            gameObject.AddComponent<KaijuTransformAgent>();
            var drone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            if (rescueMaterial) drone.GetComponent<Renderer>().sharedMaterial = rescueMaterial;
            drone.transform.SetParent(transform, false);
            drone.transform.localScale = Vector3.one * 0.5f;
            var behavior = gameObject.AddComponent<BehaviorParameters>();
            behavior.BehaviorName = "Kaiju rescue";
            behavior.BrainParameters.VectorObservationSize = 1;
            behavior.BrainParameters.ActionSpec = ActionSpec.MakeContinuous(1);
            behavior.InferenceDevice = InferenceDevice.Burst;
            behavior.BehaviorType = BehaviorType.InferenceOnly;
            behavior.Model = Resources.Load<ModelAsset>("KaijuDecisions/IdentityPolicy");
            gameObject.AddComponent<RescueInferenceAgent>();
            gameObject.AddComponent<KaijuGraphPolicy>();
            runner = gameObject.AddComponent<KaijuGraphRunner>();
            runner.Graph = Resources.Load<KaijuGraph>("KaijuDecisions/Rescue");
            gameObject.SetActive(true);
        }

        /// <summary>Register the action that attaches the survivor to the drone.</summary>
        public void Register(GraphServices services)
        {
            services.Actions.Add("rescue.pick-up", () => new Pickup(survivor, transform));
        }

        private sealed class Pickup : IGraphAction
        {
            private readonly GameObject survivor;
            private readonly Transform drone;
            public Pickup(GameObject survivor, Transform drone) { this.survivor = survivor; this.drone = drone; }
            public GraphResult Begin(GraphContext context)
            {
                survivor.transform.SetParent(drone, false);
                survivor.transform.localPosition = Vector3.up * 0.4f;
                return GraphResult.Succeeded;
            }
            public GraphResult Tick(GraphContext context, float delta) => GraphResult.Succeeded;
            public void Cancel(GraphContext context) { }
        }

    }

    /// <summary>Steers the rescue drone using the bundled identity policy.</summary>
    public sealed class RescueInferenceAgent : Agent
    {
        /// <summary>Report the remaining horizontal distance to the survivor, clamped to the unit interval.</summary>
        public override void CollectObservations(VectorSensor sensor) => sensor.AddObservation(Mathf.Clamp01(1 - transform.position.x));
        /// <summary>Advance the drone while the graph owns the policy.</summary>
        public override void OnActionReceived(ActionBuffers actions)
        {
            if (GetComponent<KaijuGraphPolicy>().AcceptActions)
                transform.position += Vector3.right * (actions.ContinuousActions[0] * 8 * Time.fixedDeltaTime);
        }
    }
}
