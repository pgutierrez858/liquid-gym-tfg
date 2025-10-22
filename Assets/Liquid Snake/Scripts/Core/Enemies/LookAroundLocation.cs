using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace LiquidSnake.Enemies
{
    [UnitTitle("Look Around Location")]
    [UnitCategory("Enemies/Actions")]
    public class LookAroundLocation : Unit
    {
        [DoNotSerialize]
        public ControlInput start;  // Input trigger for starting the action

        [DoNotSerialize]
        public ControlOutput finish;  // Output trigger when the sequence is finished

        [DoNotSerialize]
        public ValueInput gameObjectInput;  // Input for the GameObject

        [DoNotSerialize]
        public ValueInput rotationsInput;  // Input for the list of rotations (as Vector3)

        [DoNotSerialize]
        public ValueInput waitTimeInput;  // Input for the wait time between rotations

        [DoNotSerialize]
        public ValueInput rotationSpeedInput;  // Input for the rotation speed in degrees per second

        protected override void Definition()
        {
            // Define the input and output connections of the node
            start = ControlInput("start", StartRotationSequence);
            finish = ControlOutput("finish");

            // Inputs: GameObject, List of Rotations, Wait Time, Rotation Speed
            gameObjectInput = ValueInput<GameObject>("GameObject");
            rotationsInput = ValueInput("Rotations", new List<Vector3>()
            {
                new Vector3(0f, 80f, 0f),
                new Vector3(0f, -160f, 0f),
                new Vector3(0f, 80f, 0f)
            });
            waitTimeInput = ValueInput("WaitTime", 1f);  // Default wait time of 1 second
            rotationSpeedInput = ValueInput("RotationSpeed", 90f);  // Default speed of 90 degrees per second

            // Output: Finish event after all rotations are done
            Succession(start, finish);
        }

        private ControlOutput StartRotationSequence(Flow flow)
        {
            // Get the values from the input parameters
            GameObject target = flow.GetValue<GameObject>(gameObjectInput);
            List<Vector3> rotations = flow.GetValue<List<Vector3>>(rotationsInput);
            float waitTime = flow.GetValue<float>(waitTimeInput);
            float rotationSpeed = flow.GetValue<float>(rotationSpeedInput);

            // Start the coroutine to perform the rotations
            target.GetComponent<MonoBehaviour>().StartCoroutine(RotateSequence(target, rotations, waitTime, rotationSpeed));

            return finish;  // Return the finish event after the coroutine ends
        }

        private IEnumerator RotateSequence(GameObject target, List<Vector3> rotations, float waitTime, float rotationSpeed)
        {
            Transform targetTransform = target.transform;

            foreach (Vector3 targetRotationEuler in rotations)
            {
                Quaternion initialRotation = targetTransform.rotation;
                Quaternion targetRotation = Quaternion.Euler(targetRotationEuler);

                // Rotate over time based on the rotation speed
                float timeElapsed = 0f;
                while (timeElapsed < 1f)
                {
                    timeElapsed += Time.deltaTime * (rotationSpeed / Quaternion.Angle(initialRotation, targetRotation));
                    targetTransform.rotation = Quaternion.Slerp(initialRotation, targetRotation, timeElapsed);
                    yield return null;
                }

                // Ensure the rotation is exactly as expected at the end
                targetTransform.rotation = targetRotation;

                // Wait for the specified time before going to the next rotation
                yield return new WaitForSeconds(waitTime);
            }

            // Wait after the last rotation
            yield return new WaitForSeconds(waitTime);

            CustomEvent.Trigger(target, EnemyEvents.LookAroundCompleteEvent);
        }
    } // LookAroundLocation

} // namespace LiquidSnake.Enemies
