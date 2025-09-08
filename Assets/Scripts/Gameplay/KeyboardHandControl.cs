using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FightSystem.UserPunches
{
	public class KeyboardHandControl : MonoBehaviour
	{
        [SerializeField] bool useRightHand;
		[SerializeField] float Length;
		[SerializeField] float WaitBetweenStages;
		[SerializeField] Transform LeftHand, RightHand;
		[SerializeField] Transform Target, Source;
		Vector3 leftHandLocalPos, rightHandLocalPos;
		Coroutine processing;
		WaitForFixedUpdate wait;
		WaitForSecondsRealtime longWait;
		UnityEngine.InputSystem.Keyboard keyboard;
        
        Transform requiredHand => useRightHand ? RightHand : LeftHand;
        
        Vector3 starterLocalPos => useRightHand ? rightHandLocalPos : leftHandLocalPos;
		
		void Start()
		{
			leftHandLocalPos = LeftHand.localPosition;
			rightHandLocalPos = RightHand.localPosition;
			wait = new WaitForFixedUpdate();
			longWait = new WaitForSecondsRealtime(WaitBetweenStages);
			keyboard = UnityEngine.InputSystem.Keyboard.current;
		}

		void Update()
		{
			if (processing != null) return;
			if (keyboard.aKey.wasPressedThisFrame)
			{
				processing = StartCoroutine(AnimateHand(requiredHand, Vector2.left, starterLocalPos));
			}
			else if (keyboard.wKey.wasPressedThisFrame)
			{
				processing = StartCoroutine(AnimateHand(requiredHand, Vector2.up, starterLocalPos));
			}
			else if (keyboard.dKey.wasPressedThisFrame)
			{
				processing = StartCoroutine(AnimateHand(requiredHand, Vector2.right, starterLocalPos));
			}
			else if (keyboard.xKey.wasPressedThisFrame)
			{
				processing = StartCoroutine(AnimateHand(requiredHand, Vector2.down, starterLocalPos));
			}
			else if (keyboard.sKey.wasPressedThisFrame)
			{
				processing = StartCoroutine(AnimateHand(requiredHand, Vector2.zero, starterLocalPos));
			}
		}
		
		IEnumerator AnimateHand(Transform hand, Vector2 Outstand, Vector3 localPos)
		{
			Vector3 startPos = hand.position;
			Vector3 OutstandPos;
			float Lerp = 0;
			int i;
			yield return GoToOutstand();
			yield return GoToTarget();
			yield return GoToHomePos();
			processing = null;
			
			IEnumerator GoToOutstand()
			{
				const int MaxStage = 15;
				for (i = 1; i <= MaxStage; i++)
				{
					Lerp = i / (float)MaxStage;
					RefreshOutstandPos();
					hand.position = Vector3.Lerp(startPos, OutstandPos, Lerp);
					yield return wait;
				}
				yield return longWait;
			}
			
			IEnumerator GoToTarget()
			{
				const int MaxStage = 5;
				for (i = 1; i <= MaxStage; i++)
				{
					Lerp = i / (float)MaxStage;
					RefreshOutstandPos();
					hand.position = Vector3.Lerp(OutstandPos, Target.position, Lerp);
					yield return wait;
				}
				yield return longWait;
			}
			
			IEnumerator GoToHomePos()
			{
				const int MaxStage = 15;
				startPos = hand.localPosition;
				for (i = 1; i <= MaxStage; i++)
				{
					Lerp = i / (float)MaxStage;
					hand.localPosition = Vector3.Lerp(startPos, localPos, Lerp);
					yield return wait;
				}
			}
			
			void RefreshOutstandPos()
			{
				var Direction = (Source.position - Target.position).normalized;
				if (Outstand.Equals(Vector2.zero))
				{
					OutstandPos = Target.position + Direction * Length;
					return;
				}
				var Up = Vector3.Cross(Direction, -Source.right);
				var Hook = Vector3.Cross(Direction, Vector3.up);
				OutstandPos = Target.position + (Up * Outstand.y + Hook * Outstand.x) * Length;
			}
		}
	}
}