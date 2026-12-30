// OwnCamera.cs (Remilia): Camera changes during her big attacks.
using UnityEngine;

namespace RemiliaScarlet;

public class OwnCamera
{
	public float rise;

	private const float Thick = 0.22f;

	private const float Nearest = 1.3f;

	private readonly Transform player;

	private readonly int walls;

	private float far;

	private float high;

	private float farFor;

	private float back;

	private float lift;

	private float over;

	private bool overIsMeant;

	private Vector3 overHer;

	private float yaw;

	private float pitch;

	private Transform moved;

	private Vector3 wasAt;

	private Quaternion wasTurned;

	private static readonly Vector3 Shoulder = new Vector3(1.25f, 0.6f, -4.4f);

	private const float Highest = 6f;

	private const float Lowest = 86f;

	private Quaternion AimTurn => Quaternion.Euler(pitch, yaw, 0f);

	public float AimYaw => yaw;

	public float Strays { get; private set; }

	public Vector3 AimWay => AimTurn * Vector3.forward;

	public Vector3 AimFrom => overHer + Quaternion.Euler(Mathf.Max(pitch - 17f, pitch * 0.72f), yaw, 0f) * Shoulder;

	public OwnCamera(Transform player, int walls)
	{
		this.player = player;
		this.walls = walls;
	}

	public void StepBack(float metres, float seconds, float raise)
	{
		far = metres;
		farFor = seconds;
		high = raise;
	}

	public void BeginAim(Vector3 her, Vector3 first)
	{
		overHer = her;
		Vector3 vector = first - her;
		for (int i = 0; i < 3; i++)
		{
			yaw = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			pitch = Mathf.Clamp((0f - Mathf.Asin(Mathf.Clamp(vector.normalized.y, -1f, 1f))) * 57.29578f, 6f, 86f);
			vector = first - AimFrom;
		}
	}

	public void LookOver(Vector3 her, float much, Vector2 turned)
	{
		overHer = her;
		over = much;
		overIsMeant = true;
		yaw += turned.x;
		pitch = Mathf.Clamp(pitch + turned.y, 6f, 86f);
	}

	public void Shift(Transform eye, float dt)
	{
		PutBack();
		if (!overIsMeant)
		{
			over = 0f;
		}
		overIsMeant = false;
		farFor -= dt;
		float t = 1f - Mathf.Exp(-9f * dt);
		back = Mathf.Lerp(back, (farFor > 0f) ? far : 0f, t);
		lift = Mathf.Lerp(lift, (farFor > 0f) ? high : 0f, t);
		Strays = 0f;
		if ((bool)eye && (!(Mathf.Abs(back) < 0.004f) || !(Mathf.Abs(lift) < 0.004f) || !(rise < 0.01f) || !(over <= 0f)))
		{
			moved = eye;
			wasAt = eye.localPosition;
			wasTurned = eye.localRotation;
			Vector3 position = eye.position;
			Quaternion rotation = eye.rotation;
			Vector3 vector = player.position + Vector3.up * 1.05f;
			float magnitude = (position - vector).magnitude;
			Vector3 to = position + (position - vector).normalized * Mathf.Max(back, 1.3f - magnitude) + Vector3.up * (lift * 0.5f + rise);
			Vector3 vector2 = position + rotation * Vector3.forward * (magnitude + 0.8f) + Vector3.up * (lift + rise);
			to = BeforeTheWall(vector + Vector3.up * rise, to);
			Quaternion quaternion = Quaternion.LookRotation(vector2 - to);
			if (over > 0f)
			{
				to = Vector3.Lerp(to, BeforeTheWall(overHer, AimFrom), over);
				quaternion = Quaternion.Slerp(quaternion, AimTurn, over);
			}
			Strays = (to - position).magnitude;
			eye.SetPositionAndRotation(to, quaternion);
		}
	}

	private Vector3 BeforeTheWall(Vector3 from, Vector3 to)
	{
		Vector3 vector = to - from;
		float magnitude = vector.magnitude;
		if (!(magnitude > 0.1f) || !Physics.SphereCast(from, 0.22f, vector / magnitude, out var hitInfo, magnitude, walls, QueryTriggerInteraction.Ignore))
		{
			return to;
		}
		return from + vector / magnitude * Mathf.Max(0.4f, hitInfo.distance);
	}

	public void PutBack()
	{
		if ((bool)moved)
		{
			moved.localPosition = wasAt;
			moved.localRotation = wasTurned;
		}
		moved = null;
	}
}
