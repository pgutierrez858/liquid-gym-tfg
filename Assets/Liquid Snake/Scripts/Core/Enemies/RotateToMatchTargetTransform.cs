using UnityEngine;
using Unity.VisualScripting;
using System.Collections;

namespace LiquidSnake.Enemies
{
    [UnitTitle("Rotate To Match Target Transform")]
    [UnitCategory("Enemies/Actions")]
    public class RotateToMatchTargetTransform : Unit
    {
        // Input control to start the rotation process
        [DoNotSerialize]
        public ControlInput start;

        // Output control when the rotation is finished
        [DoNotSerialize]
        public ControlOutput finish;

        // Input values for the GameObject, rotation speed, and target rotation
        [DoNotSerialize]
        public ValueInput gameObjectInput;

        [DoNotSerialize]
        public ValueInput targetTransformInput;

        [DoNotSerialize]
        public ValueInput rotationSpeedInput;

        // Define the node's structure and behavior
        protected override void Definition()
        {
            // Define the control input to trigger the node
            start = ControlInput("start", StartRotation);

            // Define the control output to signal the end of the rotation
            finish = ControlOutput("finish");

            // Define inputs for the game object to rotate, the target transform, and the rotation speed
            gameObjectInput = ValueInput<GameObject>("GameObject");
            targetTransformInput = ValueInput<Transform>("TargetTransform");
            rotationSpeedInput = ValueInput<float>("RotationSpeed", 90f); // Default to 90 degrees per second

            // Connect the flow: start -> finish
            Succession(start, finish);
        }

        // Function that starts the rotation when the node is triggered
        private ControlOutput StartRotation(Flow flow)
        {
            // Get input values from the flow
            GameObject gameObject = flow.GetValue<GameObject>(gameObjectInput);
            Transform targetTransform = flow.GetValue<Transform>(targetTransformInput);
            float rotationSpeed = flow.GetValue<float>(rotationSpeedInput);

            // Ensure the GameObject is valid
            if (gameObject == null || targetTransform == null)
            {
                Debug.LogError("Invalid GameObject or TargetTransform provided.");
                return null;
            }

            // Start the coroutine to perform the smooth rotation
            gameObject.GetComponent<MonoBehaviour>().StartCoroutine(RotateToTarget(gameObject.transform, targetTransform.rotation, rotationSpeed));

            return finish;
        }

        // Coroutine to rotate the object towards the target rotation
        private IEnumerator RotateToTarget(Transform objectTransform, Quaternion targetRotation, float rotationSpeed)
        {
            // Smoothly rotate until the object matches the target rotation
            while (Quaternion.Angle(objectTransform.rotation, targetRotation) > 0.1f)
            {
                objectTransform.rotation = Quaternion.RotateTowards(
                    objectTransform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );

                yield return null; // Wait until the next frame to continue rotating
            }

            // Ensure the final rotation matches the target exactly
            objectTransform.rotation = targetRotation;

            // Trigger the event signaling the rotation is complete
            CustomEvent.Trigger(objectTransform.gameObject, EnemyEvents.RotateToMatchTransformCompleteEvent);
        }
    }

} // namespace LiquidSnake.Enemies
